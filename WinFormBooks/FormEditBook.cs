#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using BookFormApp.Helpers;

namespace BookFormApp
{
    public class FormEditBook : Form
    {
        private int _bookId;
        private string _originalTitle;
        private string _originalAuthor;
        private decimal _originalPrice;

        private Label lblTitle = new Label();
        private Label lblAuthor = new Label();
        private Label lblPrice = new Label();
        private TextBox txtTitle = new TextBox();
        private TextBox txtAuthor = new TextBox();
        private TextBox txtPrice = new TextBox();
        private Button btnSave = new Button();
        private Button btnCancel = new Button();

        public FormEditBook(int bookId, string title, string author, string price)
        {
            _bookId = bookId;
            _originalTitle = title != null ? title : "";
            _originalAuthor = author != null ? author : "";
            _originalPrice = decimal.TryParse(price, out var p) ? p : 0;
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Sua thong tin sach";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;

            lblTitle.Text = "Ten sach:";
            lblTitle.Location = new Point(15, y);
            lblTitle.Size = new Size(80, 25);
            txtTitle.Location = new Point(100, y);
            txtTitle.Size = new Size(270, 28);
            txtTitle.Text = _originalTitle;
            y += 40;

            lblAuthor.Text = "Tac gia:";
            lblAuthor.Location = new Point(15, y);
            lblAuthor.Size = new Size(80, 25);
            txtAuthor.Location = new Point(100, y);
            txtAuthor.Size = new Size(270, 28);
            txtAuthor.Text = _originalAuthor;
            y += 40;

            lblPrice.Text = "Gia:";
            lblPrice.Location = new Point(15, y);
            lblPrice.Size = new Size(80, 25);
            txtPrice.Location = new Point(100, y);
            txtPrice.Size = new Size(270, 28);
            txtPrice.Text = _originalPrice.ToString("F2");
            y += 50;

            btnSave.Text = "Luu";
            btnSave.Location = new Point(100, y);
            btnSave.Size = new Size(100, 35);
            btnSave.Click += BtnSave_Click;

            btnCancel.Text = "Huy";
            btnCancel.Location = new Point(215, y);
            btnCancel.Size = new Size(100, 35);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, lblAuthor, txtAuthor,
                lblPrice, txtPrice, btnSave, btnCancel
            });
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách!");
                return;
            }

            try
            {
                btnSave.Enabled = false;
                btnSave.Text = "Dang luu...";

                var updateData = new
                {
                    BookID = _bookId,
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text != null ? txtAuthor.Text.Trim() : "",
                    Price = decimal.TryParse(txtPrice.Text, out var p) ? p : _originalPrice,
                    Description = "",
                    CategoryID = 1,
                    ImagePath = default(string)
                };

                await ApiHelper.PutAsync("books/" + _bookId, updateData);

                MessageBox.Show("Cap nhat thanh cong!");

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
    }
}