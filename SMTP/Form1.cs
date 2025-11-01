using Google.Apis.Auth.OAuth2;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace SMTP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private async Task<string> GetGmailAccessTokenAsync()
        {
            //
            var secrets = new ClientSecrets
            {
                ClientId = "Your client ID",
                ClientSecret = "Your SecretCode"
            };

            var scopes = new[] { "https://mail.google.com/" };

            var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                secrets,
                scopes,
                "user",
                CancellationToken.None
            );

            return await credential.GetAccessTokenForRequestAsync();
        }
        private void button_file_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Multiselect = false;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                text_path.Text = openFileDialog1.FileName;

        }

        private async void button_send_Click(object sender, EventArgs e)
        {
            try
            {
                // Створюємо лист
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(text_from.Text, text_from.Text)); //1 param name,  2 email 
                message.To.Add(new MailboxAddress(text_to.Text, text_to.Text));
                message.Subject = text_theme.Text;

                // Тіло листа
                var body = new Multipart("mixed");

                // Текстова частина з UTF-8 і QuotedPrintable
                body.Add(new TextPart("plain")
                {
                    Text = text_body.Text,
                    ContentTransferEncoding = ContentEncoding.QuotedPrintable,
                    ContentType = { Charset = "UTF-8" }
                });

                // Вкладення, якщо файл обрано
                if (!string.IsNullOrWhiteSpace(text_path.Text))
                {
                    var attachment = new MimePart()
                    {
                        Content = new MimeContent(System.IO.File.OpenRead(text_path.Text)),
                        ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                        ContentTransferEncoding = ContentEncoding.Base64,
                        FileName = System.IO.Path.GetFileName(text_path.Text)
                    };
                    body.Add(attachment);
                }

                message.Body = body;
                message.ReplyTo.Add(new MailboxAddress("Служба підтримки", "your Email"));

                // Отримуємо OAuth токен
                string accessToken = await GetGmailAccessTokenAsync();

                // Відправка листа через SMTP
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                    var oauth2 = new MailKit.Security.SaslMechanismOAuth2(text_from.Text, accessToken);
                    await client.AuthenticateAsync(oauth2);

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                MessageBox.Show("Письмо отправлено через OAuth 2.0!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при отправке письма: " + ex.Message);
            }
        }
    }
}
