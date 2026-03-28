#nullable disable
using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BookFormApp.Helpers;
using BookFormApp.Models;
using Newtonsoft.Json;

namespace BookFormApp
{
    public class FormAddBook : Form
    {
        // PUBLIC - Để Form1 truy cập
        public string _selectedImagePath;
        public TextBox txtTitle = new TextBox();
        public TextBox txtAuthor = new TextBox();
        public TextBox txtPrice = new TextBox();
        public TextBox txtDesc = new TextBox();
        public ComboBox cboCategory = new ComboBox();
        public PictureBox picPreview = new PictureBox();

        // Properties cho Edit mode
        public bool IsEditMode;
        public int? EditBookId;

        // Private controls
        private Label lblTitle = new Label();
        private Label lblAuthor = new Label();
        private Label lblPrice = new Label();
        private Label lblDesc = new Label();
        private Label lblCategory = new Label();
        private Label lblImagePath = new Label();
        private Button btnChooseImage = new Button();
        private Button btnSave = new Button();
        private Button btnCancel = new Button();

        public FormAddBook()
        {
            _selectedImagePath = "";
            IsEditMode = false;
            EditBookId = null;
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Them sach moi";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int labelX = 15, inputX = 110, y = 20, inputW = 220, rowH = 40;

            lblTitle.Text = "Ten sach *:";
            lblTitle.Location = new Point(labelX, y + 3);
            lblTitle.Size = new Size(90, 25);
            txtTitle.Location = new Point(inputX, y);
            txtTitle.Size = new Size(inputW, 28);

            y += rowH;
            lblAuthor.Text = "Tac gia:";
            lblAuthor.Location = new Point(labelX, y + 3);
            lblAuthor.Size = new Size(90, 25);
            txtAuthor.Location = new Point(inputX, y);
            txtAuthor.Size = new Size(inputW, 28);

            y += rowH;
            lblPrice.Text = "Gia:";
            lblPrice.Location = new Point(labelX, y + 3);
            lblPrice.Size = new Size(90, 25);
            txtPrice.Location = new Point(inputX, y);
            txtPrice.Size = new Size(inputW, 28);

            y += rowH;
            lblDesc.Text = "Mo ta:";
            lblDesc.Location = new Point(labelX, y + 3);
            lblDesc.Size = new Size(90, 25);
            txtDesc.Location = new Point(inputX, y);
            txtDesc.Size = new Size(inputW, 28);

            y += rowH;
            lblCategory.Text = "The loai:";
            lblCategory.Location = new Point(labelX, y + 3);
            lblCategory.Size = new Size(90, 25);
            cboCategory.Location = new Point(inputX, y);
            cboCategory.Size = new Size(inputW, 28);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            y += rowH;
            btnChooseImage.Text = "Chon anh";
            btnChooseImage.Location = new Point(inputX, y);
            btnChooseImage.Size = new Size(100, 28);
            btnChooseImage.Click += BtnChooseImage_Click;

            lblImagePath.Text = "Chua chon anh";
            lblImagePath.Location = new Point(inputX + 110, y + 5);
            lblImagePath.Size = new Size(170, 20);
            lblImagePath.ForeColor = Color.Gray;

            y += rowH;
            picPreview.Location = new Point(inputX, y);
            picPreview.Size = new Size(120, 120);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.BackColor = Color.FromArgb(245, 245, 245);

            y += 135;
            btnSave.Text = "Luu";
            btnSave.Location = new Point(inputX, y);
            btnSave.Size = new Size(100, 35);
            btnSave.Click += BtnSave_Click;

            btnCancel.Text = "Huy";
            btnCancel.Location = new Point(inputX + 115, y);
            btnCancel.Size = new Size(100, 35);
            btnCancel.Click += BtnCancel_Click;

            // ✅ QUAN TRỌNG: Thêm controls vào form
            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, lblAuthor, txtAuthor,
                lblPrice, txtPrice, lblDesc, txtDesc,
                lblCategory, cboCategory, btnChooseImage, lblImagePath,
                picPreview, btnSave, btnCancel
            });

            this.Load += FormAddBook_Load;
        }

        private void BtnCancel_Click(object sender, EventArgs e) { this.Close(); }

        private async void FormAddBook_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = IsEditMode ? "Sua thong tin sach" : "Them sach moi";
                var cats = await ApiHelper.GetAsync<Category>("categories");
                cboCategory.DataSource = cats;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryID";

                if (cboCategory.Items.Count > 0 && !IsEditMode)
                {
                    cboCategory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
        }

        private void BtnChooseImage_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif"
            };

            if (dlg.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(dlg.FileName))
            {
                _selectedImagePath = dlg.FileName;
                lblImagePath.Text = Path.GetFileName(_selectedImagePath);
                lblImagePath.ForeColor = Color.Black;

                picPreview.Image?.Dispose();
                using (var fs = File.OpenRead(_selectedImagePath))
                {
                    using var img = Image.FromStream(fs);
                    picPreview.Image = (Image)img.Clone();
                }
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách!");
                txtTitle.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out var price) || price < 0)
            {
                MessageBox.Show("Gia không hợp lệ!");
                txtPrice.Focus();
                return;
            }

            var categoryId = cboCategory.SelectedValue;
            if (categoryId == null || categoryId.ToString() == "0")
            {
                MessageBox.Show("Vui lòng chọn thể loại!");
                return;
            }

            try
            {
                btnSave.Enabled = false;
                btnSave.Text = "Dang luu...";

                if (IsEditMode && EditBookId.HasValue)
                {
                    string imagePathValue = !string.IsNullOrEmpty(_selectedImagePath)
                        ? "/Content/ImageBooks/" + Path.GetFileName(_selectedImagePath)
                        : null;

                    var updateData = new
                    {
                        BookID = EditBookId.Value,
                        Title = txtTitle.Text.Trim(),
                        Author = txtAuthor.Text != null ? txtAuthor.Text.Trim() : "",
                        Price = price,
                        Description = txtDesc.Text != null ? txtDesc.Text.Trim() : "",
                        CategoryID = Convert.ToInt32(categoryId),
                        ImagePath = imagePathValue
                    };

                    await ApiHelper.PutAsync("books/" + EditBookId.Value, updateData);
                    MessageBox.Show("Cap nhat thanh cong!");
                }
                else
                {
                    using var form = new MultipartFormDataContent();
                    form.Add(new StringContent(txtTitle.Text.Trim()), "Title");
                    form.Add(new StringContent(txtAuthor.Text != null ? txtAuthor.Text.Trim() : ""), "Author");
                    form.Add(new StringContent(price.ToString("F2")), "Price");
                    form.Add(new StringContent(txtDesc.Text != null ? txtDesc.Text.Trim() : ""), "Description");
                    form.Add(new StringContent(categoryId != null ? categoryId.ToString() : "0"), "CategoryID");

                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        var bytes = File.ReadAllBytes(_selectedImagePath);
                        var content = new ByteArrayContent(bytes);
                        var ext = Path.GetExtension(_selectedImagePath).ToLower();
                        var contentType = ext == ".png" ? "image/png" :
                                         ext == ".gif" ? "image/gif" :
                                         ext == ".bmp" ? "image/bmp" : "image/jpeg";
                        content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                        form.Add(content, "ImageFile", Path.GetFileName(_selectedImagePath));
                    }

                    await ApiHelper.PostFormAsync("books", form);
                    MessageBox.Show("Them sach thanh cong!");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Luu";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picPreview.Image != null)
            {
                picPreview.Image.Dispose();
            }
            base.OnFormClosed(e);
        }
    }
}