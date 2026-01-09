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
    /// this is the first "screen" (or form/frame) for a sample 
    /// Java(using NetBeans and its visual designer) final project.Since we are 
    /// * using a 'hybrid' method(using the NetBeas designer and modifying designs
    ///  * with code) the designer added "main" method is left and controls are coded
    ///   * by double clicking or right clicking the objects.For more details and
    ///    * information about the designer, etc.please refer to the examples: Graphics1,
    ///     * Graphics2, and Graphics3.java files from our original optional Graphics and
    ///     * User Interface(UI) unit in this same project...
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
