using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace FinalProjectJavaToCSharp
{
    /// <summary>
    /// This is the first "screen" (or form/frame) for a sample 
    /// C# (using Visual Studio) final project. 
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Jump to the second screen
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
