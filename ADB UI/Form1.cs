using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADB_UI
{
    public partial class Form1 : Form
    {
        bool confirmedFR = false;
        public void RunADBCommand(string command)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c adb {command}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();


                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                
            }

        }

        public string ADBShellCommand(string command)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c adb shell {command}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                

                process.WaitForExit();

                return output;

            }

        }

        public void RunFastBootCommand(string command)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c fastboot {command}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();


            }

        }

        public bool CheckFastboot()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c fastboot devices",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (output == null)
                {
                    return false;
                }
                else if (output == "")
                {
                    return false;
                }
                return true;

            }

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RunADBCommand("reboot bootloader");
            panel1.BringToFront();

            timer1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RunADBCommand("reboot");
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RunADBCommand("reboot recovery");
            nocmdpnl.BringToFront();
            MessageBox.Show("Your turn! First press the power button and hold it, then press volume up then release both if in recovery!");
            nocmdpnl.SendToBack();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            RunFastBootCommand("reboot");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            RunADBCommand("shell /data/app/moe.shizuku.privileged.api-VY1XkRPN54oDG57khKBnqA==/lib/arm64/libshizuku.so");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (confirmedFR == false)
            {
                MessageBox.Show("Are you sure? press again to confirm");
                confirmedFR = true;
                return;
            }
            RunADBCommand("reboot bootloader");
            panel1.BringToFront();
            MessageBox.Show("Press OK when in fastboot (DOWNLOAD MODE) etc");
            //RunFastBootCommand(" -w") // WIPES DATA
            // Ooo Scary ^
            RunFastBootCommand("reboot");
            panel1.SendToBack();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += $"{ADBShellCommand(textBox1.Text)}\n";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            string keyPath = @"HKEY_CURRENT_USER\Software\WhoopsADBUTIL";
            string valueName = "PW";
            string valueData = textBox3.Text;

            Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string keyPath = @"HKEY_CURRENT_USER\Software\WhoopsADBUTIL";
            string valueName = "PIN";
            string valueData = textBox2.Text;

            Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            var pin = Registry.GetValue("HKEY_CURRENT_USER\\Software\\WhoopsADBUTIL", "PIN", "0000");
            if (pin == "0000")
            {
                MessageBox.Show("Pin is 0000 or never saved!");
                return;
            }
            if (ADBShellCommand($"locksettings verify --old {pin}") == $"Old password '{pin}' didn't match")
            {
                MessageBox.Show("Password has been changed from last save!");
                return;
            }
            panel3.BringToFront();
            MessageBox.Show("Please go on this screen and press OK to continue");
            


            ADBShellCommand($"locksettings set-pin --old {pin} 1234");
            ADBShellCommand("input keyevent 62");
            System.Threading.Thread.Sleep(50);

            ADBShellCommand("input text 1234");
            System.Threading.Thread.Sleep(250);

            ADBShellCommand("input keyevent 66");
            System.Threading.Thread.Sleep(250);


            ADBShellCommand("locksettings clear --old 1234");
            panel3.SendToBack();
            MessageBox.Show("PIN REMOVED!!");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            var pin = Registry.GetValue("HKEY_CURRENT_USER\\Software\\WhoopsADBUTIL", "PW", "0000");
            if (pin == "0000")
            {
                MessageBox.Show("Password is 0000 or never saved!");
                return;
            }
            if (ADBShellCommand($"locksettings verify --old {pin}") == $"Old password '{pin}' didn't match")
            {
                MessageBox.Show("Password has been changed from last save!");
                return;
            }
            panel3.BringToFront();
            MessageBox.Show("Please go on this screen and press OK to continue");



            ADBShellCommand($"locksettings set-password --old {pin} WhoopsADBUTIL");
            ADBShellCommand("input keyevent 62");
            System.Threading.Thread.Sleep(50);

            ADBShellCommand("input text WhoopsADBUTIL");
            System.Threading.Thread.Sleep(250);

            ADBShellCommand("input keyevent 66");
            System.Threading.Thread.Sleep(250);

            ADBShellCommand("locksettings clear --old WhoopsADBUTIL");

            panel3.SendToBack();
            MessageBox.Show("PASSWORD REMOVED!!");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Select APK to install";
            openFileDialog1.Filter = "Android Application Files|*.apk";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox4.Text = openFileDialog1.FileName;
            }
            
            
            
        }

        private void button14_Click(object sender, EventArgs e)
        {
            RunADBCommand($"install {textBox4.Text}");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c devmgmt.msc",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = startInfo })
            {
                process.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CheckFastboot())
            {
                panel1.SendToBack();
                timer1.Stop();
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            panel1.BringToFront();
            if (MessageBox.Show("DISCLAIMER, I AM NOT RESPONSIBLE FOR BRICKED DEVICES, YOUR WARRENTY IS VOID IF YOU CLICK OK AND CONFIRM ON THE PHONE", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.Cancel)
            {
                panel1.SendToBack();
                return;
            }
            
            RunADBCommand("reboot bootloader");
            timer1.Start();
            RunFastBootCommand("oem unlock");

        }

        private void button16_Click(object sender, EventArgs e)
        {
            panel1.BringToFront();
            if (MessageBox.Show("DISCLAIMER, I AM NOT RESPONSIBLE FOR BRICKED DEVICES, YOUR WARRENTY IS VOID IF YOU CLICK OK AND CONFIRM ON THE PHONE", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.Cancel)
            {
                panel1.SendToBack();
                return;
            }

            RunADBCommand("reboot bootloader");
            timer1.Start();
            RunFastBootCommand("oem lock");
        }
    }
}
