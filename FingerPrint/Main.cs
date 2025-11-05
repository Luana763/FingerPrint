using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Features2D;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Data.SQLite;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace FingerPrint
{
    public partial class Main : Form {
        public Main() {
            InitializeComponent();
            Carrega_Original();
        }

        private void CompareButton_Click(object sender, EventArgs e) {

            if (picOriginal.Image == null) {
                MessageBox.Show("Por favor carregue uma digital.", "Digital não carregada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            string dbPath = @"Data Source=C:\work\FingerPrint\FPrint.db";
            Bitmap bmpOriginal = new Bitmap(picOriginal.Image);
            Image<Gray, byte> imgOriginal = bmpOriginal.ToImage<Gray, byte>();

            // Binarização
            Image<Gray, byte> binOriginal = imgOriginal.CopyBlank();
            CvInvoke.Threshold(imgOriginal, binOriginal, 0, 255, ThresholdType.Binary | ThresholdType.Otsu);

            // ORB da imagem original
            var orb = new ORB();
            var kpOriginal = new VectorOfKeyPoint();
            var descOriginal = new Mat();
            orb.DetectAndCompute(binOriginal, null, kpOriginal, descOriginal, false);

            int bestIdUser = -1;
            double bestScore = 0;
            // Variáveis para visualização
            Image<Gray, byte> bestBinaryCompare = null;
            VectorOfKeyPoint bestKeypointsCompare = null;
            VectorOfVectorOfDMatch bestMatches = null;

            using (var conn = new SQLiteConnection(dbPath)) {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT iduser, foto_amostra FROM finger_amostra", conn))
                using (var reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        int iduser = reader.GetInt32(0);
                        byte[] fotoBytes = (byte[])reader["foto_amostra"];

                        using (var ms = new MemoryStream(fotoBytes)) {
                            Bitmap bmpCompare = new Bitmap(ms);
                            Image<Gray, byte> imgCompare = bmpCompare.ToImage<Gray, byte>();

                            Image<Gray, byte> binCompare = imgCompare.CopyBlank();
                            CvInvoke.Threshold(imgCompare, binCompare, 0, 255, ThresholdType.Binary | ThresholdType.Otsu);

                            var kpCompare = new VectorOfKeyPoint();
                            var descCompare = new Mat();
                            orb.DetectAndCompute(binCompare, null, kpCompare, descCompare, false);

                            var matcher = new BFMatcher(DistanceType.Hamming, crossCheck: false);
                            var matches = new VectorOfVectorOfDMatch();
                            matcher.KnnMatch(descOriginal, descCompare, matches, 2, null);

                            int goodMatches = 0;
                            foreach (var match in matches.ToArrayOfArray()) {
                                if (match.Length > 1 && match[0].Distance < 0.7 * match[1].Distance)
                                    goodMatches++;
                            }

                            double score = kpOriginal.Size > 0 ? (double)goodMatches / kpOriginal.Size : 0;

                            if (score > bestScore) {
                                bestScore = score;
                                bestIdUser = iduser;
                                // Salva dados para visualização
                                bestBinaryCompare = binCompare.Clone();
                                bestKeypointsCompare = kpCompare;
                                bestMatches = matches;

                            }
                        }
                    }
                }

            }
            if (bestIdUser != -1) {

                var resultImage = new Mat();
                Features2DToolbox.DrawMatches(
                    binOriginal, kpOriginal,
                    bestBinaryCompare, bestKeypointsCompare,
                    bestMatches, resultImage,
                    new MCvScalar(0, 255, 0), new MCvScalar(255, 0, 0),
                    null, Features2DToolbox.KeypointDrawType.Default);

                picVetor.Image = resultImage.ToBitmap();


                // 🔵 Keypoints da imagem original
                var keypointImage = new Mat();
                Features2DToolbox.DrawKeypoints(binOriginal, kpOriginal, keypointImage, new Bgr(Color.Blue), Features2DToolbox.KeypointDrawType.Default);
                picKeypoint.Image = keypointImage.ToBitmap();

                // 🔴 Contornos (Canny) da imagem original
                Image<Gray, byte> edges = binOriginal.Canny(100, 200);
                picContorno.Image = edges.ToBitmap();

                
                // 🟡 Imagem binarizada da amostra mais parecida
                picBinary.Image = bestBinaryCompare.ToBitmap();

                using (var conn = new SQLiteConnection(dbPath)) {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("SELECT id, nome, cargo, foto FROM usuario WHERE id = @id", conn)) {
                        cmd.Parameters.AddWithValue("@id", bestIdUser);

                        using (var reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                idText.Text = reader["id"].ToString();
                                nomeText.Text = reader["nome"].ToString();
                                cargoText.Text = reader["cargo"].ToString();

                                byte[] fotoBytes = (byte[])reader["foto"];
                                using (var ms = new MemoryStream(fotoBytes)) {
                                    picFoto.Image = Image.FromStream(ms);
                                }
                            } else {
                                MessageBox.Show("Usuário não encontrado na tabela 'usuario'.");
                            }
                        }
                    }
                }
                // Lista de PictureBoxes
                PictureBox[] picBoxes = { pic1, pic2, pic3, pic4, pic5, pic6, pic7, pic8 };
                Label[] lblBoxes = { lbl1, lbl2, lbl3, lbl4, lbl5, lbl6, lbl7, lbl8 };

                // Limpa imagens e textos anteriores
                for (int i = 0; i < picBoxes.Length; i++) {
                    picBoxes[i].Image = null;
                    lblBoxes[i].Text = "";
                }

                CvInvoke.Threshold(imgOriginal, binOriginal, 0, 255, ThresholdType.Binary | ThresholdType.Otsu);
                orb.DetectAndCompute(binOriginal, null, kpOriginal, descOriginal, false);

                // Conexão com banco
                using (var conn = new SQLiteConnection(dbPath)) {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("SELECT foto_amostra FROM finger_amostra WHERE iduser = @iduser LIMIT 8", conn)) {
                        cmd.Parameters.AddWithValue("@iduser", bestIdUser);

                        using (var reader = cmd.ExecuteReader()) {
                            int index = 0;
                            while (reader.Read() && index < picBoxes.Length) {
                                byte[] imgBytes = (byte[])reader["foto_amostra"];
                                using (var ms = new MemoryStream(imgBytes)) {
                                    Bitmap bmpCompare = new Bitmap(ms);
                                    Image<Gray, byte> imgCompare = bmpCompare.ToImage<Gray, byte>();
                                    Image<Gray, byte> binCompare = imgCompare.CopyBlank();
                                    CvInvoke.Threshold(imgCompare, binCompare, 0, 255, ThresholdType.Binary | ThresholdType.Otsu);

                                    var kpCompare = new VectorOfKeyPoint();
                                    var descCompare = new Mat();
                                    orb.DetectAndCompute(binCompare, null, kpCompare, descCompare, false);

                                    var matcher = new BFMatcher(DistanceType.Hamming, crossCheck: false);
                                    var matches = new VectorOfVectorOfDMatch();
                                    matcher.KnnMatch(descOriginal, descCompare, matches, 2, null);

                                    int goodMatches = 0;
                                    foreach (var match in matches.ToArrayOfArray()) {
                                        if (match.Length > 1 && match[0].Distance < 0.7 * match[1].Distance)
                                            goodMatches++;
                                    }

                                    double score = kpOriginal.Size > 0 ? (double)goodMatches / kpOriginal.Size : 0;

                                    // Exibe imagem e score
                                    picBoxes[index].Image = bmpCompare;
                                    lblBoxes[index].Text = $"{score:P2}%";

                                    index++;
                                }
                            }
                        }
                    }
                }



            } else {
                MessageBox.Show("Nenhuma correspondência relevante encontrada.");
            }

        }

        private void btSave_Click(object sender, EventArgs e) {
            string dbPath = @"Data Source=C:\work\FingerPrint\FPrint.db";
            string imageFolder = @"C:\tmp\teste";

            try {
                using (var connection = new SQLiteConnection(dbPath)) {
                    connection.Open();

                    var imageFiles = Directory.GetFiles(imageFolder, "*.bmp"); // You can change to *.jpg or *.png

                    int iduser = 10; // You can customize this
                    int seq = 1;

                    foreach (var filePath in imageFiles) {
                        byte[] imageBytes = File.ReadAllBytes(filePath);

                        using (var cmd = new SQLiteCommand("INSERT INTO finger_amostra (iduser, seq, foto_amostra) VALUES (@iduser, @seq, @foto)", connection)) {
                            cmd.Parameters.AddWithValue("@iduser", iduser);
                            cmd.Parameters.AddWithValue("@seq", seq);
                            cmd.Parameters.AddWithValue("@foto", imageBytes);
                            cmd.ExecuteNonQuery();
                        }

                        seq++;
                    }

                    MessageBox.Show("Images inserted successfully!");
                }
            } catch (Exception ex) {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void Carrega_Original() {
            string dbPath = @"Data Source=C:\work\FingerPrint\FPrint.db";

            flpImagens.Controls.Clear(); // Clear previous thumbnails

            using (var connection = new SQLiteConnection(dbPath)) {
                connection.Open();

                using (var cmd = new SQLiteCommand("SELECT id, fingerreal FROM finger_real", connection))
                using (var reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        int id = reader.GetInt32(0);
                        byte[] imageBytes = (byte[])reader["fingerreal"];

                        using (var ms = new MemoryStream(imageBytes)) {
                            Image img = Image.FromStream(ms);

                            PictureBox thumb = new PictureBox {
                                Image = img,
                                Width = 55,
                                Height = 55,
                                SizeMode = PictureBoxSizeMode.Zoom,
                                Tag = img, // Store full image for later
                                Cursor = Cursors.Hand,
                                Margin = new Padding(5)
                            };

                            thumb.Click += Thumb_Click;
                            flpImagens.Controls.Add(thumb);
                        }
                    }
                }
            }
        }

        private void Thumb_Click(object sender, EventArgs e) {
            PictureBox thumb = sender as PictureBox;
            if (thumb?.Tag is Image fullImage) {
                picOriginal.Image = fullImage;
            }
        }

       

    }
}
