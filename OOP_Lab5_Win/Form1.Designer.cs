using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace OOP_Lab5_Win
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNomA;
        private System.Windows.Forms.TextBox txtDenA;
        private System.Windows.Forms.TextBox txtNomB;
        private System.Windows.Forms.TextBox txtDenB;
        private System.Windows.Forms.TextBox txtRealA;
        private System.Windows.Forms.TextBox txtImagA;
        private System.Windows.Forms.TextBox txtRealB;
        private System.Windows.Forms.TextBox txtImagB;
        private System.Windows.Forms.TextBox txtOutput;

       
        private System.Windows.Forms.Button btnFracTest;
        private System.Windows.Forms.Button btnComplexTest;

        private System.Windows.Forms.Label lblHeaderFrac;
        private System.Windows.Forms.Label lblHeaderComplex;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.Label lblReal;
        private System.Windows.Forms.Label lblImag;
        private System.Windows.Forms.Label lblRowA1;
        private System.Windows.Forms.Label lblRowB1;
        private System.Windows.Forms.Label lblRowA2;
        private System.Windows.Forms.Label lblRowB2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNomA = new TextBox();
            txtDenA = new TextBox();
            txtNomB = new TextBox();
            txtDenB = new TextBox();
            txtRealA = new TextBox();
            txtImagA = new TextBox();
            txtRealB = new TextBox();
            txtImagB = new TextBox();
            txtOutput = new TextBox();
            btnFracTest = new Button();
            btnComplexTest = new Button();
            lblHeaderFrac = new Label();
            lblHeaderComplex = new Label();
            lblNom = new Label();
            lblDen = new Label();
            lblReal = new Label();
            lblImag = new Label();
            lblRowA1 = new Label();
            lblRowB1 = new Label();
            lblRowA2 = new Label();
            lblRowB2 = new Label();

            // txtNomA
            txtNomA.Location = new Point(41, 43);
            txtNomA.Name = "txtNomA";
            txtNomA.Size = new Size(100, 27);
            txtNomA.TabIndex = 4;
            
            // txtDenA
            txtDenA.Location = new Point(160, 40);
            txtDenA.Name = "txtDenA";
            txtDenA.Size = new Size(100, 27);
            txtDenA.TabIndex = 5; 
           
            // txtNomB
            txtNomB.Location = new Point(40, 80);
            txtNomB.Name = "txtNomB";
            txtNomB.Size = new Size(100, 27);
            txtNomB.TabIndex = 6;
            
            // txtDenB 
            txtDenB.Location = new Point(160, 80);
            txtDenB.Name = "txtDenB";
            txtDenB.Size = new Size(100, 27);
            txtDenB.TabIndex = 7;
     
            // txtRealA
            txtRealA.Location = new Point(40, 149);
            txtRealA.Name = "txtRealA";
            txtRealA.Size = new Size(100, 27);
            txtRealA.TabIndex = 13;
            
            // txtImagA
            txtImagA.Location = new Point(160, 149);
            txtImagA.Name = "txtImagA";
            txtImagA.Size = new Size(100, 27);
            txtImagA.TabIndex = 14;
            
            // txtRealB 
            txtRealB.Location = new Point(40, 189);
            txtRealB.Name = "txtRealB";
            txtRealB.Size = new Size(100, 27);
            txtRealB.TabIndex = 15;
             
            // txtImagB
            txtImagB.Location = new Point(160, 189);
            txtImagB.Name = "txtImagB";
            txtImagB.Size = new Size(100, 27);
            txtImagB.TabIndex = 16;
            
            // txtOutput
            txtOutput.Location = new Point(41, 268);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(443, 260);
            txtOutput.TabIndex = 18;
            
            // btnFracTest
            btnFracTest.Location = new Point(280, 40);
            btnFracTest.Name = "btnFracTest";
            btnFracTest.Size = new Size(150, 63);
            btnFracTest.TabIndex = 8;
            btnFracTest.Text = "Тест дробів";
            btnFracTest.Click += btnFracTest_Click;
         
            // btnComplexTest
            btnComplexTest.Location = new Point(280, 149);
            btnComplexTest.Name = "btnComplexTest";
            btnComplexTest.Size = new Size(150, 63);
            btnComplexTest.TabIndex = 17;
            btnComplexTest.Text = "Тест комплексних";
            btnComplexTest.Click += btnComplexTest_Click;
            
            // lblHeaderFrac
            lblHeaderFrac.Location = new Point(0, 0);
            lblHeaderFrac.Name = "lblHeaderFrac";
            lblHeaderFrac.Size = new Size(100, 23);
            lblHeaderFrac.TabIndex = 0;
            
            // lblHeaderComplex
            lblHeaderComplex.Location = new Point(0, 0);
            lblHeaderComplex.Name = "lblHeaderComplex";
            lblHeaderComplex.Size = new Size(100, 23);
            lblHeaderComplex.TabIndex = 0;
           
            // lblNom
            lblNom.Location = new Point(41, 9);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(99, 31);
            lblNom.TabIndex = 0;
            lblNom.Text = "Чисельник";

            // lblDen
            lblDen.Location = new Point(160, 9);
            lblDen.Name = "lblDen";
            lblDen.Size = new Size(91, 28);
            lblDen.TabIndex = 1;
            lblDen.Text = "Знаменник";
           
            // lblReal 
            lblReal.Location = new Point(40, 120);
            lblReal.Name = "lblReal";
            lblReal.Size = new Size(86, 26);
            lblReal.TabIndex = 9;
            lblReal.Text = "Дійсна";
           
            // lblImag
            lblImag.Location = new Point(160, 120);
            lblImag.Name = "lblImag";
            lblImag.Size = new Size(127, 26);
            lblImag.TabIndex = 10;
            lblImag.Text = "Уявна частина";
            lblImag.Click += lblImag_Click;
             
            // lblRowA1
            lblRowA1.Location = new Point(10, 40);
            lblRowA1.Name = "lblRowA1";
            lblRowA1.Size = new Size(25, 23);
            lblRowA1.TabIndex = 2;
            lblRowA1.Text = "A:";
           
            // lblRowB1
            lblRowB1.Location = new Point(10, 80);
            lblRowB1.Name = "lblRowB1";
            lblRowB1.Size = new Size(25, 23);
            lblRowB1.TabIndex = 3;
            lblRowB1.Text = "B:";
          
            // lblRowA2
            lblRowA2.Location = new Point(10, 152);
            lblRowA2.Name = "lblRowA2";
            lblRowA2.Size = new Size(25, 23);
            lblRowA2.TabIndex = 11;
            lblRowA2.Text = "A:";
           
            // lblRowB2
            lblRowB2.Location = new Point(10, 192);
            lblRowB2.Name = "lblRowB2";
            lblRowB2.Size = new Size(25, 23);
            lblRowB2.TabIndex = 12;
            lblRowB2.Text = "B:";
             
            // Form1
            ClientSize = new Size(682, 540);
            Controls.Add(lblNom);
            Controls.Add(lblDen);
            Controls.Add(lblRowA1);
            Controls.Add(lblRowB1);
            Controls.Add(txtNomA);
            Controls.Add(txtDenA);
            Controls.Add(txtNomB);
            Controls.Add(txtDenB);
            Controls.Add(btnFracTest);
            Controls.Add(lblReal);
            Controls.Add(lblImag);
            Controls.Add(lblRowA2);
            Controls.Add(lblRowB2);
            Controls.Add(txtRealA);
            Controls.Add(txtImagA);
            Controls.Add(txtRealB);
            Controls.Add(txtImagB);
            Controls.Add(btnComplexTest);
            Controls.Add(txtOutput);
            Name = "Form1";
            Text = "OOP Lab5 WinForm";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}