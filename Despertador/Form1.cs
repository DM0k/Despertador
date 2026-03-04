
using System.Media; // usado para tocar um som WAV

namespace Despertador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tmrRelogio_Tick(object sender, EventArgs e)
        {
            lblRelogio.Text = DateTime.Now.ToLongTimeString();

            if (chkDespertar.Checked)
            {
                if (lblRelogio.Text == mskDespertar.Text)
                {
                    chkDespertar.Checked = false;

                    // tom o som
                    SoundPlayer som = new SoundPlayer(
                        @"C:\Windows\Media\Alarm01.wav"
                        );

                    som.Play();

                    MessageBox.Show(
                        "Hora de Despertar!",
                        "Informação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblRelogio.Text = DateTime.Now.ToLongTimeString();
        }

        private void chkDespertar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDespertar.Checked) 
            { 
                chkDespertar.Text = "Ativado";
            }
            else
            {
                chkDespertar.Text = "Desativado";
            }
        }
    }
}
