using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Breakout
{
    public partial class FormLeaderboard : Form
    {
        string playername;
        string totalScore;
        public FormLeaderboard()
        {
            InitializeComponent();
            playername = FormMain.playerName;
            totalScore = FormGame.highScore;
            if (!string.IsNullOrEmpty(totalScore))
            {
                if (int.TryParse(totalScore, out int scoreVal))
                {
                    UpdateLeaderboard();
                }
            }

            DisplayTopScores();
        }

        private void UpdateLeaderboard()
        {
            // กำหนดพจนานุกรมเพื่อเก็บคะแนนสูงสุดสำหรับแต่ละผู้เล่น
            Dictionary<string, int> highestScores = new Dictionary<string, int>();

            // อ่านคะแนนที่มีอยู่และอัปเดตพจนานุกรม
            if (File.Exists("userdata.txt"))
            {
                foreach (var line in File.ReadAllLines("userdata.txt"))
                {
                    var parts = line.Split(' ');
                    if (parts.Length == 2)
                    {
                        var name = Decrypt(parts[0]);
                        var score = Decrypt(parts[1]);
                        if (int.TryParse(score, out int scoreVal))
                        {
                            // หากผู้เล่นมีอยู่ในพจนานุกรมแล้ว อัปเดตคะแนนหากคะแนนใหม่สูงกว่า
                            if (highestScores.ContainsKey(name))
                            {
                                if (scoreVal > highestScores[name])
                                {
                                    highestScores[name] = scoreVal;
                                }
                            }
                            else
                            {
                                // หากผู้เล่นไม่มีอยู่ในพจนานุกรม ให้เพิ่มเข้าไป
                                highestScores.Add(name, scoreVal);
                            }
                        }
                    }
                }
            }

            // ตรวจสอบว่าคะแนนปัจจุบันของผู้เล่นมากกว่าคะแนนสูงสุดที่ผู้เล่นเคยมีหรือไม่
            if (highestScores.ContainsKey(playername))
            {
                int currentScore = int.Parse(totalScore);
                if (currentScore > highestScores[playername])
                {
                    highestScores[playername] = currentScore;
                }
            }
            else
            {
                // หากผู้เล่นปัจจุบันไม่มีในdict ให้เพิ่มเข้าไป
                highestScores.Add(playername, int.Parse(totalScore));
            }

            // แปลงเป็นลิสและเรียงลำดับเพื่อให้ได้คะแนนสูงสุด 5 อันดับ
            var topScores = highestScores.OrderByDescending(x => x.Value).Take(5).ToList();

            // เขียนคะแนนสูงสุด 5 อันดับกลับไปยังไฟล์
            using (StreamWriter data = new StreamWriter("userdata.txt", false))
            {
                foreach (var entry in topScores)
                {
                    string userEncrypt = Encrypt(entry.Key);
                    string scoreEncrypt = Encrypt(entry.Value.ToString());

                    data.WriteLine($"{userEncrypt} {scoreEncrypt}");
                }
            }
        }

        private void DisplayTopScores()
        {
            List<string> displayScores = new List<string>();
            if (File.Exists("userdata.txt"))
            {
                foreach (var line in File.ReadAllLines("userdata.txt"))
                {
                    var parts = line.Split(' ');
                    if (parts.Length == 2)
                    {
                        var name = Decrypt(parts[0]);
                        var score = Decrypt(parts[1]);
                        displayScores.Add($"Name: {name}   :  {score}");
                    }
                }
            }

            label1.Text = string.Join(Environment.NewLine, displayScores);
        }

        private string Encrypt(string input)
        {
            return new string(input.Select(c => (char)(c + 11)).ToArray());
        }

        private string Decrypt(string output)
        {
            return new string(output.Select(c => (char)(c - 11)).ToArray());
        }
    }
}