using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProjectJavaToCSharp
{

    /// <summary>
    /// this is the second "screen" (or form/frame) for a sample C# (using 
    /// Visual Studio) final project.
    /// </summary>
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void picTarget_MouseClick(object sender, MouseEventArgs e)
        {
            stats[0] = stats[0] + 1;     // Add one to the array index tracking hits
            lblHits.Text = "Hits: " + stats[0];                   // Display to user
            moveTarget();
        }

        private void Form2_MouseClick(object sender, MouseEventArgs e)
        {
            stats[1] = stats[1] + 1;   // Add one to the array index tracking misses
            lblMisses.Text = ("Misses: " + stats[1]);             // Display to user
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            moveTarget();                          // Call method to position target
        }

        private void Form2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'q')                          // Check for specific key
            {
                Application.Exit();                                  // Exit program
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            lblTime.Text = "Time Remaining: " + time;
            if (time == 0)
            {
                Application.Exit();
            }
        }

        private int[] stats = new int[2];           // Array storing game statistics
        private int time = 60;                   // Variable tracking time countdown


        /// <summary>
        /// Generates a random number in a range between two numbers
        /// </summary>
        /// <param name="low">the lowest number in the range</param>
        /// <param name="high">the highest number in the range</param>
        /// <returns>random number less than or equal to low and greater than or equal to high</returns>
        private static int random(int low, int high)
        {
            Random rand = new Random();
            double seed = rand.NextDouble();
            double L = (double)low;
            double H = (double)high;
            double number = (H - L + 1) * seed + L;
            return (int)number;

            // Note: the code could also be written other ways like...
            //return (int)(( high - low + 1) * Math.random() + low);   
        }

        /// <summary>
        /// Randomly position the target label on screen
        /// </summary>
        private void moveTarget()
        {
            int w = picTarget.Width;              // Get width from the label
            int h = picTarget.Height;            // Get height from the label
            int formWidth = this.Width;                     // Get form width
            int formHeight = this.Height;                  // Get form height
            int x = random(0, formWidth - w);    // Generate a random x value
            int y = random(0, formHeight - h);   // Generate a random y value
            picTarget.Location = new Point(x, y);         // Reposition label
        }

    }
}
