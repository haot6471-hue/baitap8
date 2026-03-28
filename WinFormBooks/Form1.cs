#nullable disable
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BookFormApp;
using BookFormApp.Helpers;
using BookFormApp.Models;

namespace WinFormBooks
{
    public partial class Form1 : Form
    {
        // ✅ Khai báo controls
        private TextBox txtKeyword = new TextBox();
        private Button btnSearch = new Button();
        private Button btnOpenAdd = new Button();
        private Button btnEdit = new Button();
        private Button btnDelete = new Button();
        private DataGridView dgvBooks = new DataGridView();
        private Label lblSearch = new Label();
        private Label lblTitle = new Label();
        private Panel pnlTop = new Panel();
        private Panel pnlToolbar = new Panel();

        // ✅ Constructor - PHẢI GỌI InitUI()
        public Form1()
        {
            InitUI();  // ← QUAN TRỌNG: Gọi InitUI để tạo giao diện
        }

        // ✅ METHOD InitUI - Tạo toàn bộ giao diện
        private void InitUI()
        {
            this.Text = "Quan Ly Sach";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // Panel tiêu đề
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 55;
            pnlTop.BackColor = Color.FromArgb(62, 52, 137);

            lblTitle.Text = "QUAN LY SACH";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 13);
            pnlTop.Controls.Add(lblTitle);

            // Panel toolbar
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 55;
            pnlToolbar.BackColor = Color.White;

            lblSearch.Text = "Tim kiem:";
            lblSearch.Location = new Point(12, 17);
            lblSearch.Size = new Size(90, 28);

            txtKeyword.Location = new Point(105, 14);
            txtKeyword.Size = new Size(280, 30);
            txtKeyword.Font = new Font("Segoe UI", 10f);
            txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            txtKeyword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) btnSearch.PerformClick();
            };

            btnSearch.Text = "Tim kiem";
            btnSearch.Location = new Point(395, 13);
            btnSearch.Size = new Size(100, 30);
            btnSearch.BackColor = Color.FromArgb(62, 52, 137);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Click += async (s, e) =>
            {
                string kw = txtKeyword.Text.Trim();
                await LoadBooks("books/search?keyword=" + Uri.EscapeDataString(kw));
            };

            btnOpenAdd.Text = "+ Them sach";
            btnOpenAdd.Location = new Point(505, 13);
            btnOpenAdd.Size = new Size(110, 30);
            btnOpenAdd.BackColor = Color.FromArgb(40, 167, 69);
            btnOpenAdd.ForeColor = Color.White;
            btnOpenAdd.FlatStyle = FlatStyle.Flat;
            btnOpenAdd.Click += async (s, e) =>
            {
                using var form = new FormAddBook();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    await LoadBooks("books");
                }
            };

            btnEdit.Text = "Sua";
            btnEdit.Location = new Point(625, 13);
            btnEdit.Size = new Size(90, 30);
            btnEdit.BackColor = Color.FromArgb(255, 153, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += async (s, e) =>
            {
                if (dgvBooks.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui long chon sach can sua!");
                    return;
                }
                int id = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["Ma"].Value);
                await EditBook(id);
            };

            btnDelete.Text = "Xoa";
            btnDelete.Location = new Point(725, 13);
            btnDelete.Size = new Size(90, 30);
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += async (s, e) =>
            {
                if (dgvBooks.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui long chon sach can xoa!");
                    return;
                }
                int id = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["Ma"].Value);
                var confirm = MessageBox.Show("Ban co chac muon xoa?", "Xac nhan",
                    MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    await ApiHelper.DeleteAsync("books/" + id);
                    await LoadBooks("books");
                }
            };

            pnlToolbar.Controls.AddRange(new Control[]
            { lblSearch, txtKeyword, btnSearch, btnOpenAdd, btnEdit, btnDelete });

            // DataGridView
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.Font = new Font("Segoe UI", 9.5f);
            dgvBooks.RowTemplate.Height = 36;

            // Thêm controls vào form
            this.Controls.Add(dgvBooks);
            this.Controls.Add(pnlToolbar);
            this.Controls.Add(pnlTop);

            // Load data khi form mở
            this.Load += async (s, e) => await LoadBooks("books");
        }

        // ✅ METHOD LoadBooks - Load dữ liệu từ API
        private async Task LoadBooks(string endpoint)
        {
            try
            {
                btnSearch.Enabled = false;
                btnSearch.Text = "Dang tai...";

                var books = await ApiHelper.GetAsync<Book>(endpoint);
                var display = books.Select(b => new
                {
                    Ma = b.BookID,
                    Ten_Sach = b.Title != null ? b.Title : "",
                    Tac_Gia = b.Author != null ? b.Author : "",
                    Gia = b.Price.HasValue ? b.Price.Value.ToString("N0") + " d" : "",
                    The_Loai = b.Category != null && b.Category.CategoryName != null ? b.Category.CategoryName : "N/A",
                    Anh = b.ImagePath != null ? b.ImagePath : ""
                }).ToList();

                dgvBooks.DataSource = display;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi ket noi API!\n" + ex.Message);
            }
            finally
            {
                btnSearch.Enabled = true;
                btnSearch.Text = "Tim kiem";
            }
        }

        // ✅ METHOD EditBook - Sửa sách
        private async Task EditBook(int bookId)
        {
            try
            {
                var book = await ApiHelper.GetByIdAsync<Book>("books", bookId);
                if (book == null)
                {
                    MessageBox.Show("Khong tim thay sach!");
                    return;
                }

                using var form = new FormAddBook();
                form.IsEditMode = true;
                form.EditBookId = bookId;

                form.txtTitle.Text = book.Title != null ? book.Title : "";
                form.txtAuthor.Text = book.Author != null ? book.Author : "";
                form.txtPrice.Text = book.Price.HasValue ? book.Price.Value.ToString("F2") : "0";
                form.txtDesc.Text = book.Description != null ? book.Description : "";

                var categories = await ApiHelper.GetAsync<Category>("categories");
                form.cboCategory.DataSource = categories;
                form.cboCategory.DisplayMember = "CategoryName";
                form.cboCategory.ValueMember = "CategoryID";

                if (book.CategoryID.HasValue)
                {
                    form.cboCategory.SelectedValue = book.CategoryID;
                }

                if (!string.IsNullOrEmpty(book.ImagePath))
                {
                    form._selectedImagePath = Path.Combine(
                        Environment.CurrentDirectory,
                        "Content", "ImageBooks",
                        Path.GetFileName(book.ImagePath));

                    if (File.Exists(form._selectedImagePath))
                    {
                        using var fs = File.OpenRead(form._selectedImagePath);
                        if (form.picPreview.Image != null)
                        {
                            form.picPreview.Image.Dispose();
                        }
                        using var img = Image.FromStream(fs);
                        form.picPreview.Image = (Image)img.Clone();
                    }
                }

                if (form.ShowDialog() == DialogResult.OK)
                {
                    await LoadBooks("books");
                    MessageBox.Show("Cap nhat thanh cong!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
        }
    }
}