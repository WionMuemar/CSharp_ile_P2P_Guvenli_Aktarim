using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net; 
using System.Net.Sockets; 
using System.Threading;
using System.Drawing.Imaging;
using System.IO;
using NAudio.Wave; // Ses yakalama ve oynatma için

namespace P2P_Guvenli_Aktarim
{
    public partial class Form1 : Form
    {
        TcpListener dinleyici; 
        TcpClient istemci;    
        NetworkStream akis;    
        Thread dinlemeThread;
        VeriIsleyici isleyici = new VeriIsleyici(); // Güvenlik motorumuz hazır
        Thread veriOkumaThread;
        bool yayinDevamEdiyor = false;
        WaveInEvent mikrofon; // Sesi yakalayan birim
        WaveOutEvent hoparlor; // Gelen sesi çalan birim
        BufferedWaveProvider sesSaglayici; // Gelen ses verilerini tamponda tutar
        bool yayinDuraklatildi = false; // Yayın açık ama veri gönderme kesildi mi?
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            lblDurum.Text = "Port açılıyor...";

            dinlemeThread = new Thread(new ThreadStart(BaglantiBekle));
            dinlemeThread.IsBackground = true;
            dinlemeThread.Start();

            btnBaslat.Enabled = false;
        }

        private void BaglantiBekle()
        {
            try
            {
                // Varsa eski dinleyiciyi temizle
                if (dinleyici != null) { dinleyici.Stop(); }

                dinleyici = new TcpListener(IPAddress.Any, 5000);
                dinleyici.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                dinleyici.Start();

                // BURASI ÇOK ÖNEMLİ: Eğer buraya kadar geldiyse CMD'de sonuç çıkmalı.
                this.Invoke((MethodInvoker)delegate {
                    lblDurum.Text = "5000 Portu Dinleniyor... Bağlantı Bekleniyor.";
                });

                istemci = dinleyici.AcceptTcpClient();
                akis = istemci.GetStream();
                istemci.ReceiveBufferSize = 65535 * 10;
                istemci.SendBufferSize = 65535 * 10;
                istemci.NoDelay = true;
                akis.ReadTimeout = 5000; // 5 saniye veri gelmezse hata ver, donma
                akis.WriteTimeout = 5000;
                // ... geri kalan ses başlatma kodların aynı kalabilir ...

                this.Invoke((MethodInvoker)delegate {
                    lblDurum.Text = "Bağlantı Kuruldu!";
                    lblDurum.ForeColor = Color.Green;
                });

                veriOkumaThread = new Thread(new ThreadStart(VeriOku));
                veriOkumaThread.IsBackground = true;
                veriOkumaThread.Start();
            }
            catch (Exception ex)
            {
                // Hata varsa mutlaka görelim
                this.Invoke((MethodInvoker)delegate {
                    MessageBox.Show("Port Açma Hatası: " + ex.Message);
                    btnBaslat.Enabled = true;
                    lblDurum.Text = "Hata oluştu.";
                });
            }
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            btnBaglan.Enabled = false;
            lblDurum.Text = "Bağlanıyor...";

            Thread baglanThread = new Thread(() =>
            {
                int denemeSayisi = 0;
                bool baglandi = false;

                while (denemeSayisi < 3 && !baglandi)
                {
                    try
                    {
                        denemeSayisi++;
                        this.Invoke((MethodInvoker)(() => lblDurum.Text = $"Deneme {denemeSayisi}/3..."));

                        if (istemci != null) { try { istemci.Close(); } catch { } }

                        istemci = new TcpClient();
                        // ÖNEMLİ: Bağlantı isteğini başlat
                        IAsyncResult result = istemci.BeginConnect(txtIP.Text.Trim(), 5000, null, null);

                        // 3 saniye bekle
                        baglandi = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));

                        if (baglandi && istemci.Connected)
                        {
                            // Bağlantıyı resmi olarak tamamla
                            istemci.EndConnect(result);

                            akis = istemci.GetStream();
                            istemci.NoDelay = true;

                            // Ses Sistemini Hazırla
                            sesSaglayici = new BufferedWaveProvider(new WaveFormat(8000, 16, 1));
                            hoparlor = new WaveOutEvent();
                            hoparlor.Init(sesSaglayici);
                            hoparlor.Play();

                            this.Invoke((MethodInvoker)delegate {
                                lblDurum.Text = "Bağlantı Başarılı!";
                                lblDurum.ForeColor = Color.Green;
                            });

                            if (veriOkumaThread == null || !veriOkumaThread.IsAlive)
                            {
                                veriOkumaThread = new Thread(new ThreadStart(VeriOku)) { IsBackground = true };
                                veriOkumaThread.Start();
                            }
                        }
                        else
                        {
                            baglandi = false;
                            Thread.Sleep(1000);
                        }
                    }
                    catch (Exception)
                    {
                        baglandi = false;
                        Thread.Sleep(1000);
                    }
                }

                if (!baglandi)
                {
                    this.Invoke((MethodInvoker)delegate {
                        MessageBox.Show("Port Dinleniyor Ama Bağlantı Reddedildi!\n\nOlası Sebepler:\n1- Antivirüs/Firewall engeli.\n2- IP yanlış (127.0.0.1 dene).\n3- Sunucu tarafında 'Portu Aç' butonuna basılmadı.");
                        lblDurum.Text = "Bağlantı Başarısız.";
                        btnBaglan.Enabled = true;
                    });
                }
            });
            baglanThread.IsBackground = true;
            baglanThread.Start();
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            try
            {
                if (akis != null && akis.CanWrite && !string.IsNullOrWhiteSpace(txtMesaj.Text))
                {
                    byte[] hamVeri = Encoding.UTF8.GetBytes(txtMesaj.Text);

                    byte[] sikistirilmis = isleyici.Sikistir(hamVeri);
                    byte[] aesli = isleyici.AES_Sifrele(sikistirilmis);
                    byte[] sonVeri = isleyici.XOR_Islemi(aesli);

                    // ANALİZ LOGU: Şifreli halinin Hex görünümü (İlk 10 byte)
                    string hexKaniti = BitConverter.ToString(sonVeri.Take(Math.Min(sonVeri.Length, 10)).ToArray()).Replace("-", " ");
                    this.Invoke((MethodInvoker)delegate {
                        txtLog.AppendText($"[MESAJ] Şifreli Çıktı: {hexKaniti}...\r\n");
                    });

                    byte[] boyutBilgisi = BitConverter.GetBytes(sonVeri.Length);
                    byte[] tur = { 1 };
                    lock (akis)
                    {
                        akis.Write(tur, 0, 1);
                        akis.Write(boyutBilgisi, 0, 4);
                        akis.Write(sonVeri, 0, sonVeri.Length);
                        akis.Flush();
                    }
                    lstMesajlar.Items.Add("Siz: " + txtMesaj.Text);
                    lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1; // En son mesaja odaklan
                    txtMesaj.Clear();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }
        private void VeriOku()
        {
            try
            {
                while (istemci != null && istemci.Connected)
                {
                    // 1. TÜRÜ OKU
                    int veriTuru = akis.ReadByte();
                    if (veriTuru == -1) break;

                    // 2. BOYUTU OKU
                    byte[] boyutHam = new byte[4];
                    int okunanBoyut = 0;
                    while (okunanBoyut < 4)
                    {
                        int r = akis.Read(boyutHam, okunanBoyut, 4 - okunanBoyut);
                        if (r <= 0) return;
                        okunanBoyut += r;
                    }
                    int paketBoyutu = BitConverter.ToInt32(boyutHam, 0);

                    // 3. PAKETİ OKU
                    byte[] paketHam = new byte[paketBoyutu];
                    int toplamOkunan = 0;
                    while (toplamOkunan < paketBoyutu)
                    {
                        int r = akis.Read(paketHam, toplamOkunan, paketBoyutu - toplamOkunan);
                        if (r <= 0) return;
                        toplamOkunan += r;
                    }

                    // 4. İŞLEME (UI'yı dondurmamak için Task.Run, ama dosya için özel önlem)
                    Task.Run(() => {
                        try
                        {
                            byte[] xorCoz = isleyici.XOR_Coz(paketHam);
                            byte[] aesCoz = isleyici.AES_SifreCoz(xorCoz);
                            byte[] orijinal = isleyici.SikistirmayiAc(aesCoz);

                            if (veriTuru == 1) // Metin
                            {
                                string msj = Encoding.UTF8.GetString(orijinal);
                                this.BeginInvoke((MethodInvoker)(() => lstMesajlar.Items.Add("Karşı: " + msj)));
                            }
                            else if (veriTuru == 2) // Ses
                            {
                                sesSaglayici?.AddSamples(orijinal, 0, orijinal.Length);
                            }
                            else if (veriTuru == 3) // Ekran
                            {
                                using (var ms = new MemoryStream(orijinal))
                                {
                                    var img = Image.FromStream(ms);
                                    this.BeginInvoke((MethodInvoker)(() => {
                                        picEkran.Image?.Dispose(); // Eski resmi bellekten at
                                        picEkran.Image = img;
                                    }));
                                }
                            }
                            else if (veriTuru == 4) // Dosya
                            {
                                DosyaKaydetHazirlik(orijinal);
                            }
                        }
                        catch { /* Paket çözüm hatası */ }
                    });
                }
            }
            catch { /* Bağlantı koptu */ }
        }

        private void DosyaKaydetHazirlik(byte[] veri)
        {
            int isimUzunlugu = BitConverter.ToInt32(veri, 0);
            string dosyaAdi = Encoding.UTF8.GetString(veri, 4, isimUzunlugu);
            byte[] dosyaIcerigi = veri.Skip(4 + isimUzunlugu).ToArray();

            // Dialog açma işlemini Invoke ile yapmalısın
            this.Invoke((MethodInvoker)delegate {
                using (SaveFileDialog sfd = new SaveFileDialog { FileName = dosyaAdi })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sfd.FileName, dosyaIcerigi);
                        lstMesajlar.Items.Add("Sistem: " + dosyaAdi + " kaydedildi.");
                    }
                }
            });
        }

        public byte[] EkranYakala()
        {
            // Ekran çözünürlüğünü al
            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Ekranın fotoğrafını çek
                    g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
                }

                // Görüntüyü byte dizisine (JPEG formatında) çevir
                using (MemoryStream ms = new MemoryStream())
                {
                    // Kaliteyi %50 yaparak hızı artırıyoruz (Sıkıştırma öncesi ilk adım)
                    EncoderParameters ep = new EncoderParameters(1);
                    ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 30L);
                    ImageCodecInfo jgpEncoder = GetEncoder(ImageFormat.Jpeg);

                    bitmap.Save(ms, jgpEncoder, ep);
                    return ms.ToArray();
                }
            }
        }

        // JPEG sıkıştırması için yardımcı fonksiyon
        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid) return codec;
            }
            return null;
        }
        private void picEkran_Click(object sender, EventArgs e)
        {

        }

        private void btnEkranPaylas_Click(object sender, EventArgs e)
        {
            if (!yayinDevamEdiyor)
            {
                yayinDevamEdiyor = true;
                yayinDuraklatildi = false;
                Thread yayinThread = new Thread(YayinDongusu) { IsBackground = true };
                yayinThread.Start();
                lblDurum.Text = "Yayın Başlatıldı.";
            }
        }
        private void YayinDongusu()
        {
            while (yayinDevamEdiyor)
            {
                if (yayinDuraklatildi)
                {
                    Thread.Sleep(500); // Yayın duraklatıldıysa bekle, boşuna işlemci yorma
                    continue;
                }

                try
                {
                    if (akis == null || !istemci.Connected) break;

                    byte[] ekranGörüntüsü = EkranYakala();
                    byte[] paket = isleyici.Sikistir(ekranGörüntüsü);
                    paket = isleyici.AES_Sifrele(paket);
                    paket = isleyici.XOR_Islemi(paket);

                    byte[] boyutBilgisi = BitConverter.GetBytes(paket.Length);
                    byte[] tur = { 3 };

                    lock (akis) // Burası kritik, aynı anda mesaj gönderilirse çakışmasın
                    {
                        akis.Write(tur, 0, 1);
                        akis.Write(boyutBilgisi, 0, 4);
                        akis.Write(paket, 0, paket.Length);
                        akis.Flush();
                    }
                    Thread.Sleep(200);
                }
                catch { break; }
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            yayinDuraklatildi = true;
            lblDurum.Text = "Yayın Duraklatıldı.";
            lblDurum.ForeColor = Color.Orange;
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            yayinDevamEdiyor = false;
            yayinDuraklatildi = false;

            // UI Temizliği
            this.Invoke((MethodInvoker)delegate {
                if (picEkran.Image != null)
                {
                    picEkran.Image.Dispose();
                    picEkran.Image = null;
                }
                lblDurum.Text = "Yayın Tamamen Kapatıldı.";
                lblDurum.ForeColor = Color.Red;
                picEkran.Invalidate(); // PictureBox'ı zorla tazele (siyah/boş ekran için)
            });
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            yayinDevamEdiyor = false;
            if (istemci != null) istemci.Close();
            if (dinleyici != null) dinleyici.Stop();

            // Tüm çalışan thread'leri durdurmak için
            Environment.Exit(0);
        }

        private void btnSesBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                // ÖNCE: Bağlantı var mı kontrol et?
                if (akis == null || !istemci.Connected)
                {
                    MessageBox.Show("Önce bağlantı kurmalısın!");
                    return;
                }

                mikrofon = new WaveInEvent();
                mikrofon.DeviceNumber = 0; // 0 genellikle varsayılan mikrofondur
                mikrofon.WaveFormat = new WaveFormat(8000, 16, 1);

                mikrofon.DataAvailable += (s, args) =>
                {
                    try
                    {
                        // Bağlantı koparsa kaydı durdur
                        if (akis == null || !akis.CanWrite) { mikrofon.StopRecording(); return; }

                        byte[] paket = isleyici.Sikistir(args.Buffer);
                        paket = isleyici.AES_Sifrele(paket);
                        paket = isleyici.XOR_Islemi(paket);

                        byte[] boyutBilgisi = BitConverter.GetBytes(paket.Length);
                        byte[] tur = { 2 }; // 2 = Ses

                        // Boruya güvenli yazma
                        lock (akis)
                        {
                            akis.Write(tur, 0, 1);
                            akis.Write(boyutBilgisi, 0, 4);
                            akis.Write(paket, 0, paket.Length);
                            akis.Flush();
                        }
                    }
                    catch { /* Okuma hatasında sessiz kal */ }
                };

                mikrofon.StartRecording();
                lblDurum.Text = "Ses Aktarımı Aktif";
                btnSesBaslat.Enabled = false; // Tekrar basılmasın
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mikrofon başlatılamadı! Hata: " + ex.Message);
            }
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Tüm Dosyalar|*.*|Ses Dosyaları|*.mp3|Resimler|*.jpg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] dosyaVerisi = File.ReadAllBytes(ofd.FileName);
                string dosyaAdi = Path.GetFileName(ofd.FileName);
                byte[] isimBayt = Encoding.UTF8.GetBytes(dosyaAdi);
                byte[] isimBoyutu = BitConverter.GetBytes(isimBayt.Length);

                // Paket yapısı: [İsim Boyutu (4)] + [İsim] + [Dosya İçeriği]
                byte[] birlestirilmiş = isimBoyutu.Concat(isimBayt).Concat(dosyaVerisi).ToArray();

               
                long hamBoyut = birlestirilmiş.Length; // Sıkışmadan önceki hali

                byte[] sikismisVeri = isleyici.Sikistir(birlestirilmiş);
                long sikismisBoyut = sikismisVeri.Length; // Sıkıştıktan sonraki hali

                // Sıkıştırma oranını hesapla
                double tasarruf = Math.Round((1.0 - (double)sikismisBoyut / hamBoyut) * 100, 2);

                byte[] paket = isleyici.XOR_Islemi(isleyici.AES_Sifrele(sikismisVeri));

                // KANIT LOGU
                this.Invoke((MethodInvoker)delegate {
                    txtLog.AppendText($"[SIKIŞTIRMA ANALİZİ]\r\n");
                    txtLog.AppendText($"Ham Boyut: {hamBoyut / 1024} KB\r\n");
                    txtLog.AppendText($"Sıkışmış: {sikismisBoyut / 1024} KB\r\n");
                    txtLog.AppendText($"Verimlilik: %{tasarruf} tasarruf sağlandı.\r\n");
                    txtLog.AppendText("--------------------------\r\n");
                });

                byte[] boyutBilgisi = BitConverter.GetBytes(paket.Length);
                byte[] tur = { 4 }; // 4 = Dosya Transferi

                string sifreliHex = BitConverter.ToString(paket.Take(20).ToArray()).Replace("-", " ");
                this.Invoke((MethodInvoker)delegate {
                    txtLog.AppendText($"[KANIT] Dosya Şifrelendi. İlk 20 Byte (AES+XOR): {sifreliHex}...\r\n");
                });

                lock (akis)
                {
                    akis.Write(tur, 0, 1);
                    akis.Write(boyutBilgisi, 0, 4);
                    akis.Write(paket, 0, paket.Length);
                    akis.Flush();
                }
                lstMesajlar.Items.Add("Gönderildi: " + dosyaAdi);
            }
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void DevamEt_Click(object sender, EventArgs e)
        {
            yayinDuraklatildi = false;
            lblDurum.Text = "Yayın Devam Ediyor...";
            lblDurum.ForeColor = Color.Green;
        }
    }
}
