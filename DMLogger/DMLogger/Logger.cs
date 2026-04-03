using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

public class Logger
{
    private static readonly Logger _instance = new Logger();
    public static Logger Instance => _instance;

    private BlockingCollection<string> _queue = new BlockingCollection<string>();

    private string _logLevel = "DEBUG";
    private string _filePath = "Logs/log.txt";
    private int _maxSize = 5;
    private bool _fileEnabled = true;

    private bool _dbEnabled, _emailEnabled, _apiEnabled, _eventEnabled;
    private string _apiUrl = "";
    // DB
    private string _dbConnection;
    private string _tableName;
    private string _msgColumn;
    private string _dateColumn;
    // Email
    private string _emailFrom, _emailTo, _smtp, _username, _password;
    private int _smtpPort;

    // Event Viewer
    private string _eventSource;
    private Logger()
    {
        LoadConfig();
        StartWorker();
    }

    // ================= CONFIG =================
    private void LoadConfig()
    {
        try
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logger.config");

            if (!File.Exists(path)) return;

            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            _logLevel = doc.SelectSingleNode("//logLevel").Attributes["value"].Value;

            var file = doc.SelectSingleNode("//file");
            _fileEnabled = Convert.ToBoolean(file.Attributes["enabled"].Value);
            _filePath = file.Attributes["path"].Value;
            _maxSize = Convert.ToInt32(file.Attributes["maxSizeMB"].Value);
            
          
            // DATABASE
            var db = doc.SelectSingleNode("//database");
            _dbEnabled = Convert.ToBoolean(db.Attributes["enabled"].Value);
            _dbConnection = db.Attributes["connectionString"].Value;
            _tableName = db.Attributes["table"].Value;
            _msgColumn = db.Attributes["messageColumn"].Value;
            _dateColumn = db.Attributes["dateColumn"].Value;

            // EMAIL
            var email = doc.SelectSingleNode("//email");
            _emailEnabled = Convert.ToBoolean(email.Attributes["enabled"].Value);
            _emailFrom = email.Attributes["from"].Value;
            _emailTo = email.Attributes["to"].Value;
            _smtp = email.Attributes["smtp"].Value;
            _smtpPort = Convert.ToInt32(email.Attributes["port"].Value);
            _username = email.Attributes["username"].Value;
            _password = email.Attributes["password"].Value;

            // API
            var api = doc.SelectSingleNode("//api");
            _apiEnabled = Convert.ToBoolean(api.Attributes["enabled"].Value);
            _apiUrl = api.Attributes["url"].Value;

            // EVENT VIEWER
            var ev = doc.SelectSingleNode("//eventviewer");
            _eventEnabled = Convert.ToBoolean(ev.Attributes["enabled"].Value);
            _eventSource = ev.Attributes["source"].Value;
        }
        catch { }
    }

    // ================= THREAD =================
    private void StartWorker()
    {
        Task.Run(() =>
        {
            foreach (var log in _queue.GetConsumingEnumerable())
            {
                ProcessLog(log);
            }
        });
    }

    // ================= PUBLIC =================
    public void Info(string msg, params object[] args) => Log("INFO", msg, args);
    public void Debug(string msg, params object[] args) => Log("DEBUG", msg, args);
    public void Warn(string msg, params object[] args) => Log("WARN", msg, args);
    public void Error(string msg, params object[] args) => Log("ERROR", msg, args);
    public void Fatal(string msg, params object[] args) => Log("FATAL", msg, args);

    public void Error(Exception ex, string msg = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine(msg);
        sb.AppendLine("Message: " + ex.Message);
        sb.AppendLine("StackTrace: " + ex.StackTrace);

        if (ex.InnerException != null)
            sb.AppendLine("Inner: " + ex.InnerException.Message);

        Log("ERROR", sb.ToString());
    }

    // ================= CORE =================
    private void Log(string level, string msg, params object[] args)
    {
        if (!IsEnabled(level)) return;

        string formatted = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {string.Format(msg, args)}";
        _queue.Add(formatted);
    }

    private bool IsEnabled(string level)
    {
        string[] levels = { "DEBUG", "INFO", "WARN", "ERROR", "FATAL" };
        return Array.IndexOf(levels, level) >= Array.IndexOf(levels, _logLevel);
    }

    // ================= PROCESS =================
    private void ProcessLog(string message)
    {
        if (_fileEnabled) WriteFile(message);

        if (_dbEnabled) WriteDB(message);       // optional
        if (_emailEnabled) SendEmail(message); // optional
        if (_apiEnabled) CallApi(message);     // optional
        if (_eventEnabled) WriteEvent(message);// optional
    }

    // ================= FILE =================
    private void WriteFile(string message)
    {
        try
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _filePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            RotateFile(fullPath);

            File.AppendAllText(fullPath, message + Environment.NewLine);
        }
        catch { }
    }

    private void RotateFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return;

            FileInfo fi = new FileInfo(path);
            if (fi.Length > (_maxSize * 1024 * 1024))
            {
                string newName = path.Replace(".txt", "_" + DateTime.Now.Ticks + ".txt");
                File.Move(path, newName);
            }
        }
        catch { }
    }

    // ================= OPTIONAL TARGETS =================

    private void WriteDB(string msg)
    {
        try
        {
            using (var con = new System.Data.SqlClient.SqlConnection(_dbConnection))
            {
                con.Open();

                string query = $"INSERT INTO {_tableName} ({_msgColumn}, {_dateColumn}) VALUES (@msg, GETDATE())";

                using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@msg", msg);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch { }
    }

    private void SendEmail(string msg)
    {
        try
        {
            var mail = new System.Net.Mail.MailMessage();
            mail.From = new System.Net.Mail.MailAddress(_emailFrom);
            mail.To.Add(_emailTo);
            mail.Subject = "Application Log Alert";
            mail.Body = msg;

            var smtp = new System.Net.Mail.SmtpClient(_smtp, _smtpPort);
            smtp.Credentials = new System.Net.NetworkCredential(_username, _password);
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
        catch { }
    }

    private void CallApi(string msg)
    {
        try
        {
            var request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(_apiUrl);
            request.Method = "POST";
            request.ContentType = "application/json";

            string json = "{\"message\":\"" + msg.Replace("\"", "'") + "\"}";
            byte[] data = System.Text.Encoding.UTF8.GetBytes(json);

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            request.GetResponse();
        }
        catch { }
    }

    private void WriteEvent(string msg)
    {
        try
        {
            if (!System.Diagnostics.EventLog.SourceExists(_eventSource))
            {
                System.Diagnostics.EventLog.CreateEventSource(_eventSource, "Application");
            }

            System.Diagnostics.EventLog.WriteEntry(_eventSource, msg);
        }
        catch { }
    }
}