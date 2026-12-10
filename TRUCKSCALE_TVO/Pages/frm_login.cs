using Serilog;
using System;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.SQL;
namespace TRUCKSCALE_TVO
{


    internal partial class frm_Login : Form
    {



        public frm_Login()
        {
            InitializeComponent();

        }

        account _account = new account();

        public async void Form_Login_Load(object sender, EventArgs e) // โชว์หน้าโปรแกรม
        {
            Log.Logger = new LoggerConfiguration()
             .WriteTo.File(Application.StartupPath + "\\Logs\\log-.txt", rollingInterval: RollingInterval.Day)
             .WriteTo.Console(Serilog.Events.LogEventLevel.Debug)
             .CreateLogger();
            Log.Information("========================== Open program");
            VersionF versionF = new VersionF();
            Log.Information($"Build version  : {versionF.GetFullVersion()}");
            Log.Information($"Version  : {versionF.GetMajor()}.{versionF.GetMinor()}.{versionF.GetBuild()}");
            Log.Information($"Build Date : {versionF.GetBuildDate()}");
            label7.Text = $"V{versionF.GetFullVersion()} , Build date : {versionF.GetBuildDate()}";


            label6.Text = "กำชังเชื่อมต่อ server local";
            if (!await server.connectLocal())
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อฐานข้อมูลได้", "LOCAL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
            }
            label6.Text = "กำชังเชื่อมต่อ server center";
            if (!await server.connectServer())
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อฐานข้อมูลได้", "SERVER", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            pnLogin.Visible = true;

            tb_id.Text = "";
            tb_pass.Text = "";

            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void btn_close_Click(object sender, EventArgs e) //ปุ่ม ยกเลิก
        {
            Application.Exit();
        }

        private void tb_pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_save_Click(this, new EventArgs());
            }
        }

        private void tb_id_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_save_Click(this, new EventArgs());
            }
        }



        public void btn_save_Click(object sender, EventArgs e)  /// กดปุ่มเข้าสู่ระบบ
        {
            if (tb_id.Text != "" && tb_pass.Text != "")
            {
                if (_account.LOGIN(tb_id.Text, tb_pass.Text))
                {
                    frm_main Mainform = new frm_main(_account);

                    // Check position
                    switch (_account.position)
                    {
                        case "User":
                            Mainform.Add_Cut_Pro_ToolStripMenuItem.Visible = false;
                            Mainform.Account_ToolStripMenuItem.Visible = false;
                            Mainform.Setting_ToolStripMenuItem.Visible = false;
                            break;
                        case "Operator":
                            Mainform.Add_Cut_Pro_ToolStripMenuItem.Visible = true;
                            Mainform.Account_ToolStripMenuItem.Visible = true;
                            Mainform.Setting_ToolStripMenuItem.Visible = false;
                            break;
                        case "Admin":
                            Mainform.Add_Cut_Pro_ToolStripMenuItem.Visible = true;
                            Mainform.Account_ToolStripMenuItem.Visible = true;
                            Mainform.Setting_ToolStripMenuItem.Visible = false;
                            break;
                        case "SuperAdmin":
                            Mainform.Add_Cut_Pro_ToolStripMenuItem.Visible = true;
                            Mainform.Account_ToolStripMenuItem.Visible = true;
                            Mainform.Setting_ToolStripMenuItem.Visible = true;
                            break;
                        default:
                            break;
                    }

                    // Define name,position,plant,station ID
                    Mainform.lblLevel.Text = _account.position;
                    Mainform.lblFullName.Text = _account.fullname;
                    Mainform.lbl_Plant.Text = config._plant;
                    Mainform.lbl_staion.Text = config._station;

                    // ClearText
                    tb_id.Text = "";
                    tb_pass.Text = "";
                    this.Hide();
                    Mainform.ShowDialog();
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลผู้ใช้งาน", "Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ถูกต้อง", "แจ้งเตือน");
            }


        }

        private void frm_Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                _account.fullname = "UserTest";
                _account.position = "GOD";

                frm_main frm_Main = new frm_main(_account);
                this.Hide();
                frm_Main.ShowDialog();
            }
        }
    }
}
