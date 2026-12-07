using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace StandVibe;

public sealed class MainForm : Form
{
    private readonly string dataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StandVibe", "users.json");
    private readonly List<UserRecord> users = new();
    private readonly TextBox loginBox = new();
    private readonly TextBox passwordBox = new();
    private readonly Label status = new();
    private readonly Panel content = new();
    private string? currentUser;

    public MainForm()
    {
        Text = "StandVibe";
        ClientSize = new Size(920, 600);
        MinimumSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(15, 18, 28);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        LoadUsers();
        ShowAuth();
    }

    private void LoadUsers()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);
            if (File.Exists(dataPath))
                users.AddRange(JsonSerializer.Deserialize<List<UserRecord>>(File.ReadAllText(dataPath)) ?? new());
        }
        catch { }

        EnsureOwner("unity");
        EnsureOwner("coder");
        SaveUsers();
    }

    private void EnsureOwner(string name)
    {
        var record = users.FirstOrDefault(x => x.Username.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (record == null)
            users.Add(new UserRecord { Username = name, Role = "Owner", Salt = "", PasswordHash = "" });
        else
            record.Role = "Owner";
    }

    private void SaveUsers()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);
        File.WriteAllText(dataPath, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void ShowAuth()
    {
        Controls.Clear();
        var card = new Panel { Size = new Size(420, 420), BackColor = Color.FromArgb(25, 30, 45), Location = new Point((ClientSize.Width - 420) / 2, (ClientSize.Height - 420) / 2), Anchor = AnchorStyles.None };
        Controls.Add(card);

        var logo = new Label { Text = "STANDVIBE", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = Color.FromArgb(125, 115, 255), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(25, 28, 370, 48) };
        card.Controls.Add(logo);
        card.Controls.Add(new Label { Text = "Войди или создай аккаунт", ForeColor = Color.Gainsboro, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(25, 78, 370, 28) });

        loginBox.SetBounds(55, 135, 310, 42);
        loginBox.PlaceholderText = "Логин";
        StyleInput(loginBox);
        passwordBox.SetBounds(55, 190, 310, 42);
        passwordBox.PlaceholderText = "Пароль";
        passwordBox.UseSystemPasswordChar = true;
        StyleInput(passwordBox);
        card.Controls.Add(loginBox);
        card.Controls.Add(passwordBox);

        var register = MakeButton("Создать аккаунт", 55, 255, 150, Register);
        var signIn = MakeButton("Войти", 215, 255, 150, Login);
        card.Controls.Add(register);
        card.Controls.Add(signIn);

        status.SetBounds(35, 320, 350, 60);
        status.ForeColor = Color.FromArgb(255, 190, 100);
        status.TextAlign = ContentAlignment.MiddleCenter;
        card.Controls.Add(status);

        var note = new Label { Text = "Владельцы: unity и coder · при первом входе задай пароль через регистрацию", ForeColor = Color.Gray, Font = new Font("Segoe UI", 8), AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(20, 380, 380, 28) };
        card.Controls.Add(note);
    }

    private void StyleInput(TextBox box)
    {
        box.BackColor = Color.FromArgb(38, 45, 64);
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.FixedSingle;
        box.Font = new Font("Segoe UI", 11);
    }

    private Button MakeButton(string text, int x, int y, int width, Action action)
    {
        var button = new Button { Text = text, Bounds = new Rectangle(x, y, width, 42), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(91, 82, 220), ForeColor = Color.White, Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        return button;
    }

    private void Register()
    {
        var name = loginBox.Text.Trim();
        var pass = passwordBox.Text;
        if (name.Length is < 3 or > 16) { status.Text = "Логин должен быть длиной 3–16 символов."; return; }
        if (pass.Length < 6) { status.Text = "Пароль должен содержать минимум 6 символов."; return; }

        var existing = users.FirstOrDefault(x => x.Username.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            if (existing.Role == "Owner" && string.IsNullOrEmpty(existing.PasswordHash))
            {
                SetPassword(existing, pass);
                SaveUsers();
                status.Text = "Пароль владельца задан. Теперь войди.";
                return;
            }
            status.Text = "Такой аккаунт уже существует.";
            return;
        }

        var user = new UserRecord { Username = name, Role = "Player" };
        SetPassword(user, pass);
        users.Add(user);
        SaveUsers();
        status.Text = "Аккаунт создан. Теперь войди.";
    }

    private static void SetPassword(UserRecord user, string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        user.Salt = Convert.ToBase64String(salt);
        user.PasswordHash = Convert.ToBase64String(
            Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, 32));
    }

    private void Login()
    {
        var name = loginBox.Text.Trim();
        var user = users.FirstOrDefault(x => x.Username.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
        { status.Text = "Неверный логин или пароль. Для нового аккаунта нажми «Создать аккаунт»."; return; }

        byte[] salt;
        byte[] expected;
        try { salt = Convert.FromBase64String(user.Salt); expected = Convert.FromBase64String(user.PasswordHash); }
        catch { status.Text = "Не удалось проверить пароль."; return; }

        var actual = Rfc2898DeriveBytes.Pbkdf2(passwordBox.Text, salt, 150_000, HashAlgorithmName.SHA256, 32);
        if (!CryptographicOperations.FixedTimeEquals(actual, expected))
        { status.Text = "Неверный логин или пароль."; return; }

        currentUser = user.Username;
        ShowMain(user);
    }

    private void ShowMain(UserRecord user)
    {
        Controls.Clear();
        var header = new Label { Text = "STANDVIBE", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.FromArgb(125, 115, 255), AutoSize = true, Location = new Point(35, 28) };
        Controls.Add(header);
        Controls.Add(new Label { Text = $"Привет, {user.Username}  ·  {user.Role}", Font = new Font("Segoe UI", 12), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(40, 88) });

        content.SetBounds(35, 145, ClientSize.Width - 70, 350);
        content.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        content.BackColor = Color.FromArgb(25, 30, 45);
        Controls.Add(content);
        content.Controls.Clear();
        content.Controls.Add(new Label { Text = "Игровое меню", Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(30, 28) });
        content.Controls.Add(new Label { Text = "Это стартовая desktop-версия StandVibe. Игровая арена будет добавлена отдельной сборкой Unity.", Font = new Font("Segoe UI", 11), ForeColor = Color.Gainsboro, AutoSize = false, Bounds = new Rectangle(32, 90, Math.Max(350, content.Width - 64), 70) });
        var logout = MakeButton("Выйти из аккаунта", 32, 190, 180, () => { currentUser = null; ShowAuth(); });
        content.Controls.Add(logout);
        var exit = MakeButton("Закрыть", 225, 190, 130, Close);
        content.Controls.Add(exit);
    }

    private sealed class UserRecord
    {
        public string Username { get; set; } = "";
        public string Role { get; set; } = "Player";
        public string Salt { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }
}
