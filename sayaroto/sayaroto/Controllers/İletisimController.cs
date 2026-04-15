using sayaroto.Models;
using sayaroto.Tools;
using System;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace sayaroto.Controllers
{
    public class İletisimController : Controller
    {
        // GET: İletisim
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            İletisim contact = db.İletisims.FirstOrDefault(x => x.isActive && !x.isDelete);
            if (contact != null)
            {
                return View(contact);
            }
            else
            {
                return RedirectToAction("Index", "Anasayfa");
            }
        }

        [HttpPost]
        public ActionResult SendMail(string name, string lastName, string phone, string email, string comments)
        {
            try
            {
                // Validasyon
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(comments))
                {
                    return Json(new { success = false, message = "Lütfen zorunlu alanları doldurunuz (Ad, E-posta, Mesaj)." });
                }

                // E-posta format kontrolü
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    return Json(new { success = false, message = "Geçerli bir e-posta adresi giriniz." });
                }

                // Web.config'den alıcı e-postayı al
                string toEmail = ConfigurationManager.AppSettings["SmtpTo"] ?? "info@sayaroto.net";
                
                // Mail içeriğini oluştur
                string mailSubject = "İletişim Formu - Sayar Oto";
                string mailBody = $@"
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                            .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                            .header {{ background: linear-gradient(135deg, #B41D22 0%, #DC143C 100%); color: white; padding: 20px; border-radius: 8px 8px 0 0; }}
                            .content {{ background: #f9f9f9; padding: 20px; border: 1px solid #ddd; border-top: none; }}
                            .field {{ margin-bottom: 15px; }}
                            .label {{ font-weight: bold; color: #B41D22; }}
                            .value {{ margin-top: 5px; padding: 10px; background: white; border-radius: 4px; }}
                            .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h2>Yeni İletişim Formu Mesajı</h2>
                            </div>
                            <div class='content'>
                                <div class='field'>
                                    <div class='label'>Ad:</div>
                                    <div class='value'>{name}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>Soyad:</div>
                                    <div class='value'>{lastName ?? "-"}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>Telefon:</div>
                                    <div class='value'>{phone ?? "-"}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>E-posta:</div>
                                    <div class='value'>{email}</div>
                                </div>
                                <div class='field'>
                                    <div class='label'>Mesaj:</div>
                                    <div class='value'>{comments.Replace("\n", "<br>")}</div>
                                </div>
                            </div>
                            <div class='footer'>
                                <p>Bu mesaj Sayar Oto web sitesi iletişim formundan gönderilmiştir.</p>
                                <p>Gönderim Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}</p>
                            </div>
                        </div>
                    </body>
                    </html>";

                // Mesajı veritabanına kaydet
                EntityDb db = new EntityDb();
                var contactMessage = new ContactMessage
                {
                    Name = name,
                    LastName = lastName ?? "",
                    Phone = phone ?? "",
                    Email = email,
                    Message = comments,
                    IsRead = false,
                    addDateTime = DateTime.Now,
                    isDelete = false
                };
                db.ContactMessages.Add(contactMessage);
                db.SaveChanges();

                // Mail gönder (opsiyonel - hata olsa bile mesaj kaydedilmiş olur)
                try
                {
                    Mail mail = new Mail(
                        MailSubject: mailSubject,
                        Recipient: toEmail,
                        DisplayName: "Sayar Oto İletişim Formu",
                        MailMessage: mailBody
                    );
                    Mail.Send(mail);
                }
                catch
                {
                    // Mail gönderilemezse sorun değil, mesaj zaten veritabanında
                }

                return Json(new { success = true, message = "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız." });
            }
            catch (Exception ex)
            {
                // Hata loglama (production'da log sistemi kullanılabilir)
                System.Diagnostics.Debug.WriteLine("Mail gönderme hatası: " + ex.Message);
                
                return Json(new { success = false, message = "Mesaj gönderilirken bir hata oluştu. Lütfen daha sonra tekrar deneyiniz veya telefon ile iletişime geçiniz." });
            }
        }
    }
}