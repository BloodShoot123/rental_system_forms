using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public partial class MainForm : Form
{
    private TabControl tabControl;
    private TabPage tabLogin, tabCatalog, tabCart, tabReturn, tabInventory;

    // Элементы UI
    private TextBox txtEmail, txtPass, txtRegEmail, txtRegPass, txtFullName, txtPassport, txtPhone, txtBirth;
    private Button btnLogin, btnRegister;
    private Label lblStatus;

    private ComboBox cmbCategory, cmbBrand;
    private NumericUpDown nudMaxPrice, nudMaxWeight;
    private Button btnFilterCatalog;
    private ListBox lstEquipment;
    private TextBox txtEqDetails;
    private DateTimePicker dtpStart, dtpEnd;
    private Button btnAddToCart;
    private Label lblSelectedDates;

    private List<Guid> _cartInstances = new();
    private DateTime _cartStart = DateTime.Today.AddDays(1);
    private DateTime _cartEnd = DateTime.Today.AddDays(2);

    private TextBox txtCart;
    private Label lblCartTotal;
    private Button btnRefreshCart, btnConfirm;
    private Panel _cartPanel;

    public MainForm()
    {
        InitializeComponent();
        CreateUI();
        UpdateUIByAuth();
        this.Resize += (s, e) =>
        {
            // Обновляем центрирование на всех вкладках при изменении размера окна
            UpdateCenteredControls();
        };
    }

    private void InitializeComponent()
    {
        this.Text = "Система проката туристического снаряжения";
        this.Size = new Size(900, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
    }
    private void UpdateCenteredControls()
    {
        // Этот метод будет обновлять позиции центрированных элементов
        // Можете добавить сюда обновление других центрированных элементов
    }
    private void CreateUI()
    {
        tabControl = new TabControl { Dock = DockStyle.Fill };
        Controls.Add(tabControl);

        tabLogin = new TabPage("Вход / Регистрация");
        tabCatalog = new TabPage("Каталог");
        tabCart = new TabPage("Моя бронь");
        tabReturn = new TabPage("Возврат (менеджер)");
        tabInventory = new TabPage("Инвентарь (менеджер)");

        tabControl.TabPages.AddRange(new[] { tabLogin, tabCatalog, tabCart, tabReturn, tabInventory });

        CreateLoginTab();
        CreateCatalogTab();
        CreateCartTab();
        CreateReturnTab();
        CreateInventoryTab();
    }

    private void CreateLoginTab()
    {
        // --- ПАНЕЛЬ ВХОДА ---
        var panelLogin = new Panel
        {
            Size = new Size(400, 280),
            BorderStyle = BorderStyle.FixedSingle,
            Visible = true,
            BackColor = Color.WhiteSmoke
        };

        var lblLoginTitle = new Label
        {
            Text = "Вход в систему",
            Location = new Point(120, 20),
            Width = 200,
            Font = new Font(Font.FontFamily, 14, FontStyle.Bold),
            ForeColor = Color.DarkBlue,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var y = 70;

        var l1 = new Label { Text = "Email:", Location = new Point(50, y), Width = 80, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtEmail = new TextBox { Location = new Point(140, y - 2), Width = 200, Font = new Font(Font.FontFamily, 10) };
        y += 40;

        var l2 = new Label { Text = "Пароль:", Location = new Point(50, y), Width = 80, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtPass = new TextBox { Location = new Point(140, y - 2), Width = 200, PasswordChar = '*', Font = new Font(Font.FontFamily, 10) };
        y += 50;

        btnLogin = new Button
        {
            Text = "Войти",
            Location = new Point(150, y),
            Width = 100,
            Height = 35,
            BackColor = Color.LightGreen,
            Font = new Font(Font.FontFamily, 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };

        y += 55;

        var lblNoAccount = new Label
        {
            Text = "Нет аккаунта?",
            Location = new Point(50, y),
            Width = 100,
            Font = new Font(Font.FontFamily, 10),
            TextAlign = ContentAlignment.MiddleRight
        };

        var btnShowRegister = new Button
        {
            Text = "Зарегистрироваться",
            Location = new Point(160, y - 3),
            Width = 180,
            Height = 30,
            BackColor = Color.LightSkyBlue,
            Font = new Font(Font.FontFamily, 10),
            FlatStyle = FlatStyle.Flat
        };

        // --- ПАНЕЛЬ РЕГИСТРАЦИИ ---
        var panelRegister = new Panel
        {
            Size = new Size(450, 550),
            BorderStyle = BorderStyle.FixedSingle,
            Visible = false,
            BackColor = Color.WhiteSmoke,
            AutoScroll = true
        };

        var lblRegisterTitle = new Label
        {
            Text = "Регистрация нового пользователя",
            Location = new Point(70, 20),
            Width = 310,
            Font = new Font(Font.FontFamily, 14, FontStyle.Bold),
            ForeColor = Color.DarkGreen,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var yReg = 70;

        // Email для регистрации
        var l4 = new Label { Text = "Email*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtRegEmail = new TextBox { Location = new Point(180, yReg - 2), Width = 200, Font = new Font(Font.FontFamily, 10) };
        yReg += 35;

        // Пароль для регистрации
        var l5 = new Label { Text = "Пароль*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtRegPass = new TextBox { Location = new Point(180, yReg - 2), Width = 200, PasswordChar = '*', Font = new Font(Font.FontFamily, 10) };
        var lblPassHint = new Label
        {
            Text = "мин. 8 символов",
            Location = new Point(180, yReg + 20),
            Width = 200,
            Font = new Font(Font.FontFamily, 8),
            ForeColor = Color.Gray
        };
        yReg += 45;

        // ФИО
        var l6 = new Label { Text = "ФИО*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtFullName = new TextBox { Location = new Point(180, yReg - 2), Width = 200, Font = new Font(Font.FontFamily, 10) };
        yReg += 35;

        // Паспорт
        var l7 = new Label { Text = "Паспорт*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtPassport = new TextBox { Location = new Point(180, yReg - 2), Width = 150, Font = new Font(Font.FontFamily, 10) };
        var lblPassportHint = new Label
        {
            Text = "10 цифр (серия и номер)",
            Location = new Point(180, yReg + 20),
            Width = 150,
            Font = new Font(Font.FontFamily, 8),
            ForeColor = Color.Gray
        };
        yReg += 45;

        // Дата рождения
        var l8 = new Label { Text = "Дата рождения*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtBirth = new TextBox { Location = new Point(180, yReg - 2), Width = 100, Font = new Font(Font.FontFamily, 10) };
        var lblBirthHint = new Label
        {
            Text = "дд.мм.гггг",
            Location = new Point(180, yReg + 20),
            Width = 100,
            Font = new Font(Font.FontFamily, 8),
            ForeColor = Color.Gray
        };
        yReg += 45;

        // Телефон
        var l9 = new Label { Text = "Телефон*:", Location = new Point(50, yReg), Width = 120, Font = new Font(Font.FontFamily, 10), TextAlign = ContentAlignment.MiddleRight };
        txtPhone = new TextBox { Location = new Point(180, yReg - 2), Width = 150, Font = new Font(Font.FontFamily, 10) };
        var lblPhoneHint = new Label
        {
            Text = "+7XXXXXXXXXX",
            Location = new Point(180, yReg + 20),
            Width = 150,
            Font = new Font(Font.FontFamily, 8),
            ForeColor = Color.Gray
        };
        yReg += 45;

        // Кнопки регистрации
        btnRegister = new Button
        {
            Text = "Зарегистрироваться",
            Location = new Point(180, yReg),
            Width = 200,
            Height = 35,
            BackColor = Color.LightGreen,
            Font = new Font(Font.FontFamily, 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };

        yReg += 50;

        var btnBackToLogin = new Button
        {
            Text = "← Назад ко входу",
            Location = new Point(180, yReg),
            Width = 200,
            Height = 30,
            BackColor = Color.LightGray,
            Font = new Font(Font.FontFamily, 10),
            FlatStyle = FlatStyle.Flat
        };

        // --- СТАТУСНАЯ СТРОКА ---
        lblStatus = new Label
        {
            Text = "Вы не вошли в систему",
            Size = new Size(400, 30),
            Font = new Font(Font.FontFamily, 11),
            ForeColor = Color.Red,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // --- ДОБАВЛЕНИЕ ЭЛЕМЕНТОВ НА ФОРМУ ---

        // Добавляем элементы на панель входа
        panelLogin.Controls.AddRange(new Control[]
        {
        lblLoginTitle, l1, txtEmail, l2, txtPass, btnLogin, lblNoAccount, btnShowRegister
        });

        // Добавляем элементы на панель регистрации
        panelRegister.Controls.AddRange(new Control[]
        {
        lblRegisterTitle,
        l4, txtRegEmail,
        l5, txtRegPass, lblPassHint,
        l6, txtFullName,
        l7, txtPassport, lblPassportHint,
        l8, txtBirth, lblBirthHint,
        l9, txtPhone, lblPhoneHint,
        btnRegister, btnBackToLogin
        });

        // Добавляем все на вкладку
        tabLogin.Controls.AddRange(new Control[]
        {
        panelLogin,
        panelRegister,
        lblStatus
        });

        // --- МЕТОД ДЛЯ ЦЕНТРИРОВАНИЯ ---
        void CenterControls()
        {
            var clientSize = tabLogin.ClientSize;

            // Центрируем панель входа
            if (panelLogin.Visible)
            {
                panelLogin.Location = new Point(
                    (clientSize.Width - panelLogin.Width) / 2,
                    (clientSize.Height - panelLogin.Height) / 2 - 50
                );
            }

            // Центрируем панель регистрации
            if (panelRegister.Visible)
            {
                panelRegister.Location = new Point(
                    (clientSize.Width - panelRegister.Width) / 2,
                    (clientSize.Height - panelRegister.Height) / 2 - 30
                );
            }

            // Центрируем статусную строку внизу
            lblStatus.Location = new Point(
                (clientSize.Width - lblStatus.Width) / 2,
                clientSize.Height - 50
            );
        }

        // --- ОБРАБОТЧИКИ СОБЫТИЙ ---

        // Показать форму регистрации
        btnShowRegister.Click += (s, e) =>
        {
            panelLogin.Visible = false;
            panelRegister.Visible = true;

            // Очищаем поля регистрации
            ClearRegistrationFields();

            // Центрируем элементы
            CenterControls();

            // Прокручиваем в начало
            panelRegister.AutoScrollPosition = new Point(0, 0);
        };

        // Вернуться к форме входа
        btnBackToLogin.Click += (s, e) =>
        {
            panelRegister.Visible = false;
            panelLogin.Visible = true;

            // Очищаем поля входа
            txtEmail.Text = "";
            txtPass.Text = "";

            // Центрируем элементы
            CenterControls();

            // Фокус на поле email
            txtEmail.Focus();
        };

        // Обработчик входа
        btnLogin.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Заполните все поля для входа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AuthService.Login(txtEmail.Text, txtPass.Text))
            {
                UpdateUIByAuth();
                MessageBox.Show("Успешный вход!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля после успешного входа
                txtEmail.Text = "";
                txtPass.Text = "";
            }
            else
            {
                MessageBox.Show("Неверный email или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        // Обработчик регистрации
        btnRegister.Click += (s, e) =>
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtRegEmail.Text) ||
                string.IsNullOrWhiteSpace(txtRegPass.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPassport.Text) ||
                string.IsNullOrWhiteSpace(txtBirth.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (*).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка даты рождения
            if (!DateTime.TryParse(txtBirth.Text, out var birth))
            {
                MessageBox.Show("Неверный формат даты. Используйте формат дд.мм.гггг", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка возраста
            if ((DateTime.Today - birth).TotalDays < 18 * 365)
            {
                MessageBox.Show("Возраст должен быть от 18 лет.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка email
            if (!IsValidEmail(txtRegEmail.Text))
            {
                MessageBox.Show("Некорректный email адрес.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка пароля
            if (!IsValidPassword(txtRegPass.Text))
            {
                MessageBox.Show("Пароль должен содержать не менее 8 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка паспорта
            if (!IsValidPassport(txtPassport.Text))
            {
                MessageBox.Show("Паспорт должен содержать 10 цифр (серия и номер).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка телефона
            if (!IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Некорректный номер телефона. Используйте формат +7...", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Создание пользователя
            var u = new User
            {
                Email = txtRegEmail.Text,
                PasswordHash = txtRegPass.Text,
                FullName = txtFullName.Text,
                Passport = txtPassport.Text,
                BirthDate = birth,
                Phone = txtPhone.Text,
                IsManager = false
            };

            // Регистрация
            if (AuthService.Register(u))
            {
                MessageBox.Show("Регистрация успешна!\nТеперь вы можете войти в систему.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля регистрации
                ClearRegistrationFields();

                // Переключаемся обратно на форму входа
                panelRegister.Visible = false;
                panelLogin.Visible = true;

                // Центрируем элементы
                CenterControls();

                // Заполняем email в форме входа для удобства
                txtEmail.Text = u.Email;
                txtPass.Focus();
            }
            else
            {
                MessageBox.Show("Email уже занят. Используйте другой email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        // Обработчики изменения размера
        tabLogin.Resize += (s, e) => CenterControls();
        tabLogin.SizeChanged += (s, e) => CenterControls();

        // Обработчик отображения вкладки
        tabLogin.VisibleChanged += (s, e) =>
        {
            if (tabLogin.Visible)
            {
                CenterControls();
            }
        };

        // Инициализация при загрузке
        CenterControls();
        txtEmail.Focus();
    }
    // Вспомогательный метод для очистки полей регистрации
    private void ClearRegistrationFields()
    {
        txtRegEmail.Text = "";
        txtRegPass.Text = "";
        txtFullName.Text = "";
        txtPassport.Text = "";
        txtBirth.Text = "";
        txtPhone.Text = "";
    }
    private void UpdateUIByAuth()
    {
        var user = AuthService.CurrentUser;
        if (user == null)
        {
            lblStatus.Text = "Вы не вошли в систему";
            lblStatus.ForeColor = Color.Red;

            // Удаляем вкладки, если они есть
            if (tabControl.TabPages.Contains(tabCart))
                tabControl.TabPages.Remove(tabCart);
            if (tabControl.TabPages.Contains(tabReturn))
                tabControl.TabPages.Remove(tabReturn);
            if (tabControl.TabPages.Contains(tabInventory))
                tabControl.TabPages.Remove(tabInventory);
            UpdateAddToCartButton();
        }
        else
        {
            lblStatus.Text = $"Вошли как: {user.Email} ({(user.IsManager ? "Менеджер" : "Клиент")})";
            lblStatus.ForeColor = Color.DarkGreen;

            // Добавляем вкладку корзины, если её нет
            if (!tabControl.TabPages.Contains(tabCart))
            {
                // Вставляем после каталога (индекс 2)
                if (tabControl.TabPages.Count >= 2)
                    tabControl.TabPages.Insert(2, tabCart);
                else
                    tabControl.TabPages.Add(tabCart);
            }

            // Обновляем отображение корзины при входе
            RefreshCartView();

            if (user.IsManager)
            {
                if (!tabControl.TabPages.Contains(tabReturn))
                    tabControl.TabPages.Add(tabReturn);
                if (!tabControl.TabPages.Contains(tabInventory))
                    tabControl.TabPages.Add(tabInventory);
            }
            else
            {
                if (tabControl.TabPages.Contains(tabReturn))
                    tabControl.TabPages.Remove(tabReturn);
                if (tabControl.TabPages.Contains(tabInventory))
                    tabControl.TabPages.Remove(tabInventory);
            }
            UpdateAddToCartButton();
            // Переключаемся на вкладку каталога после входа
            tabControl.SelectedTab = tabCatalog;
        }
    }

    private void CreateCatalogTab()
{
    // --- ЗАГОЛОВОК ФИЛЬТРОВ ---
    var lblFilterTitle = new Label 
    { 
        Text = "Фильтры каталога:", 
        Location = new Point(20, 20), 
        Width = 150,
        Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
        ForeColor = Color.DarkBlue
    };

    var y = 50; // Начальная позиция для элементов фильтров

    // --- ФИЛЬТР ПО КАТЕГОРИИ ---
    var lblCategory = new Label 
    { 
        Text = "Категория:", 
        Location = new Point(20, y), 
        Width = 80,
        Font = new Font(Font.FontFamily, 9)
    };
    cmbCategory = new ComboBox 
    { 
        Location = new Point(100, y - 2), 
        Width = 150,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    y += 30;

    // --- ФИЛЬТР ПО БРЕНДУ ---
    var lblBrand = new Label 
    { 
        Text = "Бренд:", 
        Location = new Point(20, y), 
        Width = 80,
        Font = new Font(Font.FontFamily, 9)
    };
    cmbBrand = new ComboBox 
    { 
        Location = new Point(100, y - 2), 
        Width = 150,
        DropDownStyle = ComboBoxStyle.DropDownList
    };
    y += 30;

    // --- ФИЛЬТР ПО ЦЕНЕ ---
    var lblMaxPrice = new Label 
    { 
        Text = "Макс. цена/сутки:", 
        Location = new Point(20, y), 
        Width = 120,
        Font = new Font(Font.FontFamily, 9)
    };
    nudMaxPrice = new NumericUpDown 
    { 
        Location = new Point(140, y - 2), 
        Width = 110,
        Maximum = 10000,
        Value = 0,
        DecimalPlaces = 0,
        ThousandsSeparator = true
    };
    var lblPriceCurrency = new Label 
    { 
        Text = "₽", 
        Location = new Point(255, y), 
        Width = 20
    };
    y += 30;

    // --- ФИЛЬТР ПО ВЕСУ ---
    var lblMaxWeight = new Label 
    { 
        Text = "Макс. вес:", 
        Location = new Point(20, y), 
        Width = 80,
        Font = new Font(Font.FontFamily, 9)
    };
    nudMaxWeight = new NumericUpDown 
    { 
        Location = new Point(100, y - 2), 
        Width = 110,
        Maximum = 50,
        Value = 0,
        DecimalPlaces = 1,
        Increment = 0.5m
    };
    var lblWeightUnit = new Label 
    { 
        Text = "кг", 
        Location = new Point(215, y), 
        Width = 20
    };
    y += 40;

    // --- КНОПКИ УПРАВЛЕНИЯ ФИЛЬТРАМИ ---
    btnFilterCatalog = new Button 
    { 
        Text = "Применить фильтры", 
        Location = new Point(20, y), 
        Width = 150,
        BackColor = Color.LightGreen,
        Font = new Font(Font.FontFamily, 9, FontStyle.Bold)
    };

    var btnResetFilters = new Button 
    { 
        Text = "Сбросить фильтры", 
        Location = new Point(180, y), 
        Width = 150,
        BackColor = Color.LightCoral,
        Font = new Font(Font.FontFamily, 9)
    };
    y += 40;

    // --- РАЗДЕЛИТЕЛЬ ---
    var separator = new Label 
    { 
        Text = "─────────────────────────────────────", 
        Location = new Point(20, y), 
        Width = 320,
        ForeColor = Color.Gray
    };
    y += 20;

    // --- СПИСОК СНАРЯЖЕНИЯ ---
    var lblEquipmentList = new Label 
    { 
        Text = "Доступное снаряжение:", 
        Location = new Point(20, y), 
        Width = 200,
        Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
        ForeColor = Color.DarkGreen
    };
    y += 30;

    lstEquipment = new ListBox 
    { 
        Location = new Point(20, y), 
        Size = new Size(320, 250),
        Font = new Font(Font.FontFamily, 9),
        ItemHeight = 20, // Увеличиваем высоту строки
        DrawMode = DrawMode.OwnerDrawVariable // Включаем ручное рисование
    };

        lstEquipment.DrawItem += (s, e) =>
        {
            e.DrawBackground();

            if (e.Index >= 0 && e.Index < lstEquipment.Items.Count)
            {
                string text = lstEquipment.Items[e.Index].ToString();

                // Можно добавить дополнительные отступы слева
                Rectangle rect = new Rectangle(e.Bounds.Left + 5, e.Bounds.Top + 3,
                                             e.Bounds.Width - 10, e.Bounds.Height - 6);

                using (Brush brush = new SolidBrush(e.ForeColor))
                {
                    e.Graphics.DrawString(text, lstEquipment.Font, brush, rect);
                }
            }

            e.DrawFocusRectangle();
        };

        var lblSelectPrompt = new Label 
    { 
        Text = "Выберите снаряжение для просмотра деталей", 
        Location = new Point(20, y + 255), 
        Width = 320,
        Font = new Font(Font.FontFamily, 8),
        ForeColor = Color.Gray
    };

    // --- ДЕТАЛЬНАЯ ИНФОРМАЦИЯ ---
    var lblDetails = new Label 
    { 
        Text = "Детальная информация:", 
        Location = new Point(360, y), 
        Width = 200,
        Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
        ForeColor = Color.DarkBlue
    };

    txtEqDetails = new TextBox 
    { 
        Location = new Point(360, y + 30), 
        Size = new Size(400, 200), 
        Multiline = true, 
        ReadOnly = true,
        Font = new Font(Font.FontFamily, 9),
        ScrollBars = ScrollBars.Vertical,
        BorderStyle = BorderStyle.FixedSingle
    };

    // --- ВЫБОР ДАТ АРЕНДЫ ---
    var lblRentalDates = new Label 
    { 
        Text = "Выбор дат аренды:", 
        Location = new Point(360, y + 240), 
        Width = 200,
        Font = new Font(Font.FontFamily, 10, FontStyle.Bold),
        ForeColor = Color.DarkGreen
    };

    var l10 = new Label { Text = "Дата начала:", Location = new Point(360, y + 270), Width = 100, Font = new Font(Font.FontFamily, 9) };
    dtpStart = new DateTimePicker 
    { 
        Location = new Point(460, y + 267), 
        Width = 150, 
        MinDate = DateTime.Today, 
        MaxDate = DateTime.Today.AddDays(30),
        Font = new Font(Font.FontFamily, 9),
        Format = DateTimePickerFormat.Short
    };

    var l11 = new Label { Text = "Дата окончания:", Location = new Point(360, y + 300), Width = 100, Font = new Font(Font.FontFamily, 9) };
    dtpEnd = new DateTimePicker 
    { 
        Location = new Point(460, y + 297), 
        Width = 150, 
        MinDate = DateTime.Today.AddDays(1), 
        MaxDate = DateTime.Today.AddDays(31),
        Font = new Font(Font.FontFamily, 9),
        Format = DateTimePickerFormat.Short
    };

    lblSelectedDates = new Label 
    { 
        Location = new Point(360, y + 330), 
        Width = 300,
        Font = new Font(Font.FontFamily, 9, FontStyle.Bold),
        ForeColor = Color.DarkRed
    };

    // --- КНОПКА ДОБАВЛЕНИЯ В КОРЗИНУ ---
    btnAddToCart = new Button 
    { 
        Text = "Добавить в бронь", 
        Location = new Point(360, y + 360), 
        Width = 150,
        Font = new Font(Font.FontFamily, 9, FontStyle.Bold)
    };

    var lblCartInfo = new Label 
    { 
        Text = $"В корзине: {_cartInstances.Count} шт.", 
        Location = new Point(520, y + 365), 
        Width = 150,
        Font = new Font(Font.FontFamily, 9)
    };

    // --- ОБРАБОТЧИКИ СОБЫТИЙ ---
    
    // Заполнение комбобоксов
    var categories = InventoryService.GetEquipment().Select(e => e.Category).Distinct().Prepend("Все категории").ToArray();
    var brands = InventoryService.GetEquipment().Select(e => e.Brand).Distinct().Prepend("Все бренды").ToArray();
    
    cmbCategory.Items.AddRange(categories);
    cmbCategory.SelectedIndex = 0;
    
    cmbBrand.Items.AddRange(brands);
    cmbBrand.SelectedIndex = 0;

    // Обработчик фильтрации
    btnFilterCatalog.Click += (s, e) => RefreshCatalog();
    
    // Обработчик сброса фильтров
    btnResetFilters.Click += (s, e) =>
    {
        cmbCategory.SelectedIndex = 0;
        cmbBrand.SelectedIndex = 0;
        nudMaxPrice.Value = 0;
        nudMaxWeight.Value = 0;
        RefreshCatalog();
        MessageBox.Show("Фильтры сброшены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
    };

    // Обработчик выбора снаряжения
    lstEquipment.SelectedIndexChanged += (s, e) =>
    {
        if (lstEquipment.SelectedItem is Equipment eq)
        {
            txtEqDetails.Text = $"Название: {eq.Name}{Environment.NewLine}\n" +
                               $"Категория: {eq.Category}\n{Environment.NewLine}" +
                               $"Бренд: {eq.Brand}\n{Environment.NewLine}" +
                               $"Цена/сутки: {eq.DailyRate} ₽\n{Environment.NewLine}" +
                               $"Залог: {eq.Deposit} ₽\n {Environment.NewLine}" +
                               $"Вес: {eq.WeightKg} кг\n {Environment.NewLine}" +
                               $"Размер: {eq.Size}\n {Environment.NewLine}" +
                               $"Описание: {eq.Description}\n\n {Environment.NewLine}" +
                               $"Доступность: {GetAvailabilityStatus(eq)}";
        }
    };

    // Обработчик изменения дат
    dtpStart.ValueChanged += (s, e) =>
    {
        _cartStart = dtpStart.Value.Date;
        dtpEnd.MinDate = _cartStart.AddDays(1);
        UpdateDateLabel();
        RefreshCatalog(); // Обновляем доступность при изменении дат
    };

    dtpEnd.ValueChanged += (s, e) =>
    {
        _cartEnd = dtpEnd.Value.Date;
        UpdateDateLabel();
        RefreshCatalog(); // Обновляем доступность при изменении дат
    };

        btnAddToCart.Click += (s, e) =>
        {
            // Проверка авторизации
            if (AuthService.CurrentUser == null)
            {
                MessageBox.Show("Для добавления в бронь необходимо войти в систему.", "Требуется авторизация",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cartInstances.Count >= 12)
            {
                MessageBox.Show("В бронь можно добавить не более 12 товаров.\n" +
                              "Оформите текущую бронь или удалите некоторые товары.",
                              "Лимит превышен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lstEquipment.SelectedItem is not Equipment eq)
            {
                MessageBox.Show("Выберите снаряжение из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cartStart = dtpStart.Value.Date;
            _cartEnd = dtpEnd.Value.Date;

            if (_cartEnd <= _cartStart)
            {
                MessageBox.Show("Дата окончания должна быть позже начала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((_cartEnd - _cartStart).TotalDays > 30)
            {
                MessageBox.Show("Максимум — 30 дней аренды.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var available = InventoryService.GetAvailableInstances(eq.Id, _cartStart, _cartEnd);
            if (!available.Any())
            {
                MessageBox.Show("Нет доступных экземпляров на выбранные даты.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var instanceId = available.First().Id;

            // Проверка на дубликат
            if (_cartInstances.Contains(instanceId))
            {
                MessageBox.Show("Этот экземпляр уже в вашей корзине.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cartInstances.Add(instanceId);
            MessageBox.Show($"{eq.Name} добавлен в бронь.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Обновляем отображение
            RefreshCartView();
            UpdateDateLabel();

            // Обновляем информацию о корзине
            lblCartInfo.Text = $"В корзине: {_cartInstances.Count} шт.";

            // Автоматически переключаемся на вкладку корзины
            tabControl.SelectedTab = tabCart;
        };

        // --- ДОБАВЛЕНИЕ ВСЕХ ЭЛЕМЕНТОВ НА ФОРМУ ---
        tabCatalog.Controls.AddRange(new Control[]
    {
        // Заголовок и фильтры
        lblFilterTitle,
        lblCategory, cmbCategory,
        lblBrand, cmbBrand,
        lblMaxPrice, nudMaxPrice, lblPriceCurrency,
        lblMaxWeight, nudMaxWeight, lblWeightUnit,
        btnFilterCatalog, btnResetFilters,
        separator,
        
        // Список снаряжения
        lblEquipmentList, lstEquipment, lblSelectPrompt,
        
        // Детальная информация
        lblDetails, txtEqDetails,
        
        // Даты аренды
        lblRentalDates, l10, dtpStart, l11, dtpEnd, lblSelectedDates,
        
        // Добавление в корзину
        btnAddToCart, lblCartInfo
    });

    // Инициализация
    RefreshCatalog();
    UpdateDateLabel();
}

// Вспомогательный метод для получения статуса доступности
private string GetAvailabilityStatus(Equipment eq)
{
    var available = InventoryService.GetAvailableInstances(eq.Id, _cartStart, _cartEnd);
    if (available.Count > 0)
    {
        return $"Доступно: {available.Count} шт. (на {(_cartEnd - _cartStart).Days} дней)";
    }
    else
    {
        return "Нет в наличии на выбранные даты";
    }
}

// Обновленный метод RefreshCatalog
private void RefreshCatalog()
{
    // Получаем значения фильтров
    string cat = cmbCategory.SelectedItem?.ToString() == "Все категории" ? "" : cmbCategory.SelectedItem?.ToString();
    string brand = cmbBrand.SelectedItem?.ToString() == "Все бренды" ? "" : cmbBrand.SelectedItem?.ToString();
    
    decimal? maxPrice = nudMaxPrice.Value == 0 ? null : (decimal?)nudMaxPrice.Value;
    double? maxWeight = nudMaxWeight.Value == 0 ? null : (double?)nudMaxWeight.Value;

    var list = InventoryService.FilterEquipment(
        category: cat,
        brand: brand,
        maxPrice: maxPrice,
        maxWeight: maxWeight
    );

    // Сохраняем текущий выбор
    var selectedItem = lstEquipment.SelectedItem;
    
    // Очищаем и заполняем список
    lstEquipment.Items.Clear();
    foreach (var eq in list)
    {
        // Форматируем отображение
        string displayText = $"{eq.Name} | {eq.Category} | {eq.Brand}";
        if (maxPrice == null || eq.DailyRate <= maxPrice)
        {
            displayText += $" | {eq.DailyRate}₽/сутки";
        }
        
        // Добавляем с объектом для доступа к свойствам
        lstEquipment.Items.Add(eq);
    }

    // Восстанавливаем выбор если возможно
    if (selectedItem != null && lstEquipment.Items.Contains(selectedItem))
    {
        lstEquipment.SelectedItem = selectedItem;
    }
    
    // Обновляем статус в корзине
    if (tabCatalog.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("В корзине:")) is Label cartLabel)
    {
        cartLabel.Text = $"В корзине: {_cartInstances.Count} шт.";
    }
}

    private void UpdateDateLabel()
    {
        lblSelectedDates.Text = $"Выбрано: {_cartStart:dd.MM} – {_cartEnd:dd.MM} ({(_cartEnd - _cartStart).Days} дн.)";
    }

    private void CreateCartTab()
{
    // --- ФИЛЬТРЫ ---
    var lblFilterTitle = new Label
    {
        Text = "Фильтры брони:",
        Location = new Point(20, 20),
        Width = 100,
        Font = new Font(Font.FontFamily, 9, FontStyle.Bold)
    };

    // Фильтр по категории
    var lblCategory = new Label { Text = "Категория:", Location = new Point(20, 50), Width = 80 };
    var cmbCartCategory = new ComboBox { Location = new Point(100, 48), Width = 120 };
    cmbCartCategory.Items.AddRange(new[] { "Все", "Палатка", "Спальник", "Рюкзак" });
    cmbCartCategory.SelectedIndex = 0;

    // Фильтр по бренду
    var lblBrand = new Label { Text = "Бренд:", Location = new Point(230, 50), Width = 50 };
    var cmbCartBrand = new ComboBox { Location = new Point(280, 48), Width = 120 };
    cmbCartBrand.Items.AddRange(new[] { "Все", "MSR", "Marmot", "Osprey" });
    cmbCartBrand.SelectedIndex = 0;

    // Фильтр по статусу
    var lblStatusFilter = new Label { Text = "Статус:", Location = new Point(410, 50), Width = 50 };
    var cmbCartStatus = new ComboBox { Location = new Point(460, 48), Width = 120 };
    cmbCartStatus.Items.AddRange(new[] { "Все", "В корзине", "Оплачено", "В аренде" });
    cmbCartStatus.SelectedIndex = 0;

    // Кнопка применения фильтров
    var btnApplyFilter = new Button { Text = "Применить", Location = new Point(590, 46), Width = 80 };
    var btnResetFilter = new Button { Text = "Сбросить", Location = new Point(680, 46), Width = 80 };

    // --- ОСНОВНАЯ ИНФОРМАЦИЯ ---
    btnRefreshCart = new Button { Text = "Обновить", Location = new Point(20, 85), Width = 100 };
    btnRefreshCart.Click += (s, e) => RefreshCartView();

    // Заменяем TextBox на Panel для размещения чекбоксов и информации
    var cartPanel = new Panel
    {
        Location = new Point(20, 125),
        Size = new Size(740, 250),
        AutoScroll = true,
        BorderStyle = BorderStyle.FixedSingle,
        Font = new Font(Font.FontFamily, 9)
    };

    // Статистика
    var lblStats = new Label
    {
        Text = "Статистика:",
        Location = new Point(20, 385),
        Width = 100,
        Font = new Font(Font.FontFamily, 9, FontStyle.Bold)
    };

    lblCartTotal = new Label
    {
        Location = new Point(20, 405),
        Width = 740,
        Font = new Font(Font.FontFamily, 9)
    };

    // Дополнительная информация
    var lblDatesInfo = new Label
    {
        Location = new Point(20, 425),
        Width = 740,
        Font = new Font(Font.FontFamily, 9)
    };

    // --- КНОПКИ ДЕЙСТВИЙ ---
    btnConfirm = new Button
    {
        Text = "Оформить заказ",
        Location = new Point(20, 455),
        Width = 150,
        BackColor = Color.LightGreen
    };

    var btnClearCart = new Button
    {
        Text = "Очистить корзину",
        Location = new Point(180, 455),
        Width = 150,
        BackColor = Color.LightCoral
    };

    var btnRemoveSelected = new Button
    {
        Text = "Удалить выбранное",
        Location = new Point(340, 455),
        Width = 150,
        BackColor = Color.LightSalmon
    };

    // Кнопка выбора всех
    var btnSelectAll = new Button
    {
        Text = "Выбрать все",
        Location = new Point(500, 455),
        Width = 120
    };

    var btnDeselectAll = new Button
    {
        Text = "Снять выделение",
        Location = new Point(630, 455),
        Width = 120
    };

    // --- ОБРАБОТЧИКИ СОБЫТИЙ ---

    // Применение фильтров
    btnApplyFilter.Click += (s, e) =>
    {
        RefreshCartViewWithFilters(cmbCartCategory.Text, cmbCartBrand.Text, cmbCartStatus.Text);
    };

    btnResetFilter.Click += (s, e) =>
    {
        cmbCartCategory.SelectedIndex = 0;
        cmbCartBrand.SelectedIndex = 0;
        cmbCartStatus.SelectedIndex = 0;
        RefreshCartView();
    };

    btnClearCart.Click += (s, e) =>
    {
        if (_cartInstances.Count > 0)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите очистить корзину?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _cartInstances.Clear();
                RefreshCartView();
                MessageBox.Show("Корзина очищена.");
            }
        }
        else
        {
            MessageBox.Show("Корзина уже пуста.");
        }
    };

    // Обработчик удаления выбранных элементов
    btnRemoveSelected.Click += (s, e) =>
    {
        var selectedIds = GetSelectedCartItems(cartPanel);
        
        if (selectedIds.Count == 0)
        {
            MessageBox.Show("Выберите элементы для удаления.", "Внимание", 
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить {selectedIds.Count} выбранных элементов из корзины?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            // Удаляем выбранные элементы из корзины
            foreach (var id in selectedIds)
            {
                _cartInstances.Remove(id);
            }
            
            RefreshCartView();
            MessageBox.Show($"Удалено {selectedIds.Count} элементов.", "Информация", 
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    };

    // Обработчик выбора всех элементов
    btnSelectAll.Click += (s, e) =>
    {
        SetAllCheckboxes(cartPanel, true);
    };

    // Обработчик снятия выделения со всех элементов
    btnDeselectAll.Click += (s, e) =>
    {
        SetAllCheckboxes(cartPanel, false);
    };

    btnConfirm.Click += (s, e) =>
    {
        if (AuthService.CurrentUser == null || _cartInstances.Count == 0)
        {
            MessageBox.Show("Нет снаряжения в броне или вы не авторизованы.");
            return;
        }

        var card = Microsoft.VisualBasic.Interaction.InputBox("Введите номер карты (16 цифр):", "Оплата", "", 300, 300);
        if (string.IsNullOrWhiteSpace(card) || card.Length != 16 || !card.All(char.IsDigit))
        {
            MessageBox.Show("Отмена оплаты.");
            return;
        }

        AuthService.CurrentUser.CardNumber = card;
        InventoryService.BookInstances(_cartInstances, _cartStart, _cartEnd, AuthService.CurrentUser.Email);
        _cartInstances.Clear();
        MessageBox.Show("Заказ оформлен! Договор доступен в истории.");
        RefreshCartView();
    };

    // --- ДОБАВЛЕНИЕ ЭЛЕМЕНТОВ НА ФОРМУ ---
    tabCart.Controls.AddRange(new Control[]
    {
        // Фильтры
        lblFilterTitle,
        lblCategory, cmbCartCategory,
        lblBrand, cmbCartBrand,
        lblStatusFilter, cmbCartStatus,
        btnApplyFilter, btnResetFilter,
        
        // Основные элементы
        btnRefreshCart, cartPanel, lblStats, lblCartTotal, lblDatesInfo,
        
        // Кнопки действий
        btnConfirm, btnClearCart, btnRemoveSelected,
        btnSelectAll, btnDeselectAll
    });

    // Сохраняем ссылку на панель для обновления
    _cartPanel = cartPanel;
    
    // Инициализация
    RefreshCartView();
    UpdateCartDatesInfo(lblDatesInfo);
}
    private List<Guid> GetSelectedCartItems(Panel panel)
    {
        var selectedIds = new List<Guid>();

        foreach (Control control in panel.Controls)
        {
            if (control is CheckBox checkBox && checkBox.Checked)
            {
                // Получаем ID из Tag
                if (checkBox.Tag is Guid itemId)
                {
                    selectedIds.Add(itemId);
                }
            }
        }

        return selectedIds;
    }
    private void SetAllCheckboxes(Panel panel, bool isChecked)
    {
        foreach (Control control in panel.Controls)
        {
            if (control is CheckBox checkBox)
            {
                checkBox.Checked = isChecked;
            }
        }
    }

    private void UpdateCartDatesInfo(Label lblDatesInfo)
    {
        if (lblDatesInfo != null)
        {
            lblDatesInfo.Text = $"Период аренды: {_cartStart:dd.MM.yyyy} - {_cartEnd:dd.MM.yyyy} ({(int)(_cartEnd - _cartStart).TotalDays} дней)";
        }
    }

    // Метод для обновления с фильтрацией
    private void RefreshCartViewWithFilters(string category, string brand, string status)
    {
        if (_cartPanel == null || lblCartTotal == null)
            return;

        // Очищаем панель
        _cartPanel.Controls.Clear();

        if (_cartInstances.Count == 0)
        {
            var emptyLabel = new Label
            {
                Text = "Корзина пуста.",
                Location = new Point(10, 10),
                Width = 300,
                Font = new Font(Font.FontFamily, 10),
                ForeColor = Color.Gray
            };
            _cartPanel.Controls.Add(emptyLabel);
            lblCartTotal.Text = "";
            return;
        }

        var days = (_cartEnd - _cartStart).Days;
        if (days <= 0) days = 1;

        var totalRent = 0m;
        var totalDeposit = 0m;
        var filteredCount = 0;
        var yPos = 10;

        foreach (var id in _cartInstances)
        {
            var inst = InventoryService.GetInstance(id);
            if (inst == null) continue;

            var eq = InventoryService.GetEquipmentById(inst.EquipmentId);
            if (eq == null) continue;

            // Применяем фильтры
            if (category != "Все" && eq.Category != category)
                continue;

            if (brand != "Все" && eq.Brand != brand)
                continue;

            // Здесь можно добавить фильтрацию по статусу
            filteredCount++;

            // Чекбокс для выбора
            var checkBox = new CheckBox
            {
                Text = $"[{eq.Category}] {eq.Brand} {eq.Name}",
                Location = new Point(10, yPos),
                Width = 300,
                Tag = id,
                Font = new Font(Font.FontFamily, 9)
            };
            _cartPanel.Controls.Add(checkBox);

            // Информация о товаре
            var rent = eq.DailyRate * days;
            totalRent += rent;
            totalDeposit += eq.Deposit;

            var infoLabel = new Label
            {
                Text = $"  Стоимость аренды: {rent}₽ ({days} дн. × {eq.DailyRate}₽/сут) | " +
                       $"Залог: {eq.Deposit}₽ | Вес: {eq.WeightKg} кг",
                Location = new Point(30, yPos + 20),
                Width = 680,
                Font = new Font(Font.FontFamily, 8)
            };
            _cartPanel.Controls.Add(infoLabel);

            // Разделитель
            var separator = new Label
            {
                Text = new string('-', 100),
                Location = new Point(10, yPos + 40),
                Width = 700,
                ForeColor = Color.LightGray
            };
            _cartPanel.Controls.Add(separator);

            yPos += 60;
        }

        if (filteredCount == 0)
        {
            var noItemsLabel = new Label
            {
                Text = "Нет элементов, соответствующих фильтрам.",
                Location = new Point(10, 10),
                Width = 300,
                Font = new Font(Font.FontFamily, 10),
                ForeColor = Color.Gray
            };
            _cartPanel.Controls.Add(noItemsLabel);
            lblCartTotal.Text = "";
        }
        else
        {
            lblCartTotal.Text = $"Найдено: {filteredCount} из {_cartInstances.Count} | " +
                               $"Итого аренда: {totalRent}₽ | " +
                               $"Итого залог: {totalDeposit}₽";
        }
    }

    // Обновленный метод RefreshCartView
    private void RefreshCartView()
    {
        if (_cartPanel == null || lblCartTotal == null)
            return;

        // Очищаем панель
        _cartPanel.Controls.Clear();

        if (_cartInstances.Count == 0)
        {
            var emptyLabel = new Label
            {
                Text = "Корзина пуста.",
                Location = new Point(10, 10),
                Width = 300,
                Font = new Font(Font.FontFamily, 10),
                ForeColor = Color.Gray
            };
            _cartPanel.Controls.Add(emptyLabel);
            lblCartTotal.Text = "";
            return;
        }

        var days = (_cartEnd - _cartStart).Days;
        if (days <= 0) days = 1;

        var totalRent = 0m;
        var totalDeposit = 0m;
        var yPos = 10;

        foreach (var id in _cartInstances)
        {
            var inst = InventoryService.GetInstance(id);
            if (inst == null) continue;

            var eq = InventoryService.GetEquipmentById(inst.EquipmentId);
            if (eq == null) continue;

            // Чекбокс для выбора
            var checkBox = new CheckBox
            {
                Text = $"[{eq.Category}] {eq.Brand} {eq.Name}",
                Location = new Point(10, yPos),
                Width = 300,
                Tag = id, // Сохраняем ID экземпляра в Tag
                Font = new Font(Font.FontFamily, 9)
            };
            _cartPanel.Controls.Add(checkBox);

            // Информация о товаре
            var rent = eq.DailyRate * days;
            totalRent += rent;
            totalDeposit += eq.Deposit;

            var infoLabel = new Label
            {
                Text = $"  Стоимость аренды: {rent}₽ ({days} дн. × {eq.DailyRate}₽/сут) | " +
                       $"Залог: {eq.Deposit}₽ | Вес: {eq.WeightKg} кг",
                Location = new Point(30, yPos + 20),
                Width = 680,
                Font = new Font(Font.FontFamily, 8)
            };
            _cartPanel.Controls.Add(infoLabel);

            // Разделитель
            var separator = new Label
            {
                Text = new string('-', 100),
                Location = new Point(10, yPos + 40),
                Width = 700,
                ForeColor = Color.LightGray
            };
            _cartPanel.Controls.Add(separator);

            yPos += 60;
        }

        // Обновляем статистику
        lblCartTotal.Text = $"Всего в корзине: {_cartInstances.Count} позиций | " +
                           $"Итого аренда: {totalRent}₽ | " +
                           $"Итого залог: {totalDeposit}₽";
    }

    private void CreateReturnTab()
    {
        var lblOrderId = new Label { Text = "Номер заказа:", Location = new Point(20, 20), Width = 120 };
        var txtOrderId = new TextBox { Location = new Point(150, 20), Width = 100 };
        var btnFindOrder = new Button { Text = "Найти", Location = new Point(260, 20), Width = 80 };
        var txtOrderInfo = new TextBox { Location = new Point(20, 60), Size = new Size(700, 200), Multiline = true,  ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        var lstItems = new ListBox { Location = new Point(20, 280), Size = new Size(400, 150) };
        var cmbDamage = new ComboBox { Location = new Point(430, 280), Width = 150 };
        cmbDamage.Items.AddRange(new[] { "Без повреждений", "Незначительные", "Критические" });
        cmbDamage.SelectedIndex = 0;
        var btnSetDamage = new Button { Text = "Применить", Location = new Point(590, 280), Width = 100 };

        var lblPenalty = new Label { Location = new Point(20, 450), Width = 500 };
        var lblRefund = new Label { Location = new Point(20, 470), Width = 500 };
        var btnCompleteReturn = new Button { Text = "Завершить возврат", Location = new Point(20, 500), Width = 150 };

        var conditionMap = new Dictionary<Guid, DamageType>();

        btnFindOrder.Click += (s, e) =>
        {
            if (!int.TryParse(txtOrderId.Text, out var id))
            {
                MessageBox.Show("Неверный номер заказа.");
                return;
            }

            var order = InventoryService.GetOrderById(id);
            if (order == null || order.Status != OrderStatus.Confirmed)
            {
                MessageBox.Show("Заказ не найден или уже завершён.");
                return;
            }

            var eqList = order.InstanceIds.Select(instId =>
            {
                var inst = InventoryService.GetInstance(instId);
                if (inst == null) return "Неизвестный экземпляр";
                var eq = InventoryService.GetEquipmentById(inst.EquipmentId);
                return eq?.Name ?? "Неизвестно";
            }).ToList();

            txtOrderInfo.Text =
                $"Заказ #{order.OrderId}\nКлиент: {order.ClientEmail}\n" +
                $"Аренда: {order.StartDate:dd.MM} – {order.EndDate:dd.MM}\n" +
                $"Статус: {order.Status}\n" +
                $"Снаряжение:\n" + string.Join("\n", eqList.Select((s, i) => $"{i + 1}. {s}"));

            lstItems.Items.Clear();
            lstItems.Items.AddRange(eqList.ToArray());
            conditionMap.Clear();
            foreach (var iid in order.InstanceIds)
                conditionMap[iid] = DamageType.None;

            cmbDamage.Enabled = lstItems.Items.Count > 0;
            btnSetDamage.Enabled = lstItems.Items.Count > 0;
        };

        lstItems.SelectedIndexChanged += (s, e) =>
        {
            if (lstItems.SelectedIndex < 0 || lstItems.SelectedIndex >= conditionMap.Values.Count()) return;
            var keys = conditionMap.Keys.ToList();
            var key = keys[lstItems.SelectedIndex];
            var damage = conditionMap[key];
            cmbDamage.SelectedIndex = damage switch
            {
                DamageType.None => 0,
                DamageType.Minor => 1,
                DamageType.Critical => 2,
                _ => 0
            };
        };

        btnSetDamage.Click += (s, e) =>
        {
            if (lstItems.SelectedIndex < 0) return;
            var keys = conditionMap.Keys.ToList();
            var key = keys[lstItems.SelectedIndex];
            conditionMap[key] = cmbDamage.SelectedIndex switch
            {
                0 => DamageType.None,
                1 => DamageType.Minor,
                2 => DamageType.Critical,
                _ => DamageType.None
            };
            MessageBox.Show("Состояние сохранено.");
        };

        btnCompleteReturn.Click += (s, e) =>
        {
            if (!int.TryParse(txtOrderId.Text, out var id)) return;
            var order = InventoryService.GetOrderById(id);
            if (order == null || order.Status != OrderStatus.Confirmed)
            {
                MessageBox.Show("Невозможно завершить возврат.");
                return;
            }

            var actualReturn = DateTime.Today;
            var isOverdue = actualReturn > order.EndDate;
            var penalty = isOverdue ? order.TotalRentCost * 0.1m : 0m;

            var totalDeposit = order.InstanceIds.Sum(iid =>
            {
                var inst = InventoryService.GetInstance(iid);
                var eq = InventoryService.GetEquipmentById(inst?.EquipmentId ?? -1);
                return eq?.Deposit ?? 0;
            });

            var deductions = 0m;
            foreach (var (iid, dmg) in conditionMap)
            {
                var inst = InventoryService.GetInstance(iid);
                var eq = InventoryService.GetEquipmentById(inst?.EquipmentId ?? -1);
                if (eq == null) continue;
                deductions += dmg switch
                {
                    DamageType.Minor => eq.Deposit * 0.2m,
                    DamageType.Critical => eq.Deposit,
                    _ => 0m
                };
            }

            var refund = Math.Max(0, totalDeposit - deductions);
            if (deductions > totalDeposit)
                MessageBox.Show("Ущерб превышает залог! Требуется доп. соглашение.");

            InventoryService.ProcessReturn(id, new Dictionary<Guid, DamageType>(conditionMap), actualReturn);

            lblPenalty.Text = $"Пеня за просрочку: {penalty:F2} ?";
            lblRefund.Text = $"Возврат залога: {refund:F2} ? (удержано: {deductions:F2} ?)";
            MessageBox.Show("Возврат завершён.");
        };

        tabReturn.Controls.AddRange(new Control[]
        {
            lblOrderId, txtOrderId, btnFindOrder, txtOrderInfo,
            lstItems, cmbDamage, btnSetDamage,
            lblPenalty, lblRefund, btnCompleteReturn
        });
    }

    private void CreateInventoryTab()
    {
        var txtLog = new TextBox { Location = new Point(20, 20), Size = new Size(700, 400), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        var btnRefresh = new Button { Text = "Обновить", Location = new Point(20, 430), Width = 100 };
        btnRefresh.Click += (s, e) =>
        {
            var lines = new List<string>();
            foreach (var inst in InventoryService.GetInstances())
            {
                var eq = InventoryService.GetEquipmentById(inst.EquipmentId);
                lines.Add($"{inst.Id} | {eq?.Name ?? "???"} | Статус: {inst.Status} | Бронь: {string.Join(", ", inst.BookedPeriods.Select(p => $"{p.Start:dd.MM}-{p.End:dd.MM}"))}");
            }
            txtLog.Text = string.Join(Environment.NewLine, lines);
        };
        btnRefresh.PerformClick();
        tabInventory.Controls.AddRange(new Control[] { txtLog, btnRefresh });
    }
   
    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        return System.Text.RegularExpressions.Regex.IsMatch(email, pattern);
    }

    private bool IsValidPassport(string passport)
    {
        if (string.IsNullOrWhiteSpace(passport)) return false;
        string digits = System.Text.RegularExpressions.Regex.Replace(passport, @"[^\d]", "");
        return digits.Length == 10;
    }

    private bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return false;
        string digits = System.Text.RegularExpressions.Regex.Replace(phone, @"[^\d]", "");
        return digits.Length == 11 && (digits[0] == '7' || digits[0] == '8');
    }

    private bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= 8;
    }

    private void UpdateAddToCartButton()
    {
        if (btnAddToCart != null)
        {
            if (AuthService.CurrentUser == null)
            {
                btnAddToCart.Text = "Войдите для бронирования";
                btnAddToCart.BackColor = Color.LightGray;
                btnAddToCart.Enabled = false;
                btnAddToCart.Font = new Font (Font.FontFamily, 7);
            }
            else
            {
                btnAddToCart.Text = "Добавить в бронь";
                btnAddToCart.BackColor = SystemColors.Control; // или другой цвет
                btnAddToCart.Enabled = true;
                btnAddToCart.Font = new Font(Font.FontFamily, 9, FontStyle.Bold);
            }
        }
    }

}

