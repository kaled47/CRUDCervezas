namespace CRUDCervezas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgv_cervezas = new DataGridView();
            gb_Acciones = new GroupBox();
            btn_agregar = new Button();
            btn_modificar = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_cervezas).BeginInit();
            gb_Acciones.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_cervezas
            // 
            dgv_cervezas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_cervezas.Location = new Point(12, 12);
            dgv_cervezas.Name = "dgv_cervezas";
            dgv_cervezas.RowHeadersWidth = 51;
            dgv_cervezas.Size = new Size(377, 188);
            dgv_cervezas.TabIndex = 0;
            // 
            // gb_Acciones
            // 
            gb_Acciones.Controls.Add(button3);
            gb_Acciones.Controls.Add(btn_modificar);
            gb_Acciones.Controls.Add(btn_agregar);
            gb_Acciones.Location = new Point(395, 13);
            gb_Acciones.Name = "gb_Acciones";
            gb_Acciones.Size = new Size(231, 187);
            gb_Acciones.TabIndex = 1;
            gb_Acciones.TabStop = false;
            gb_Acciones.Text = "Acciones";
            // 
            // btn_agregar
            // 
            btn_agregar.Location = new Point(70, 26);
            btn_agregar.Name = "btn_agregar";
            btn_agregar.Size = new Size(94, 29);
            btn_agregar.TabIndex = 0;
            btn_agregar.Text = "Agregar";
            btn_agregar.UseVisualStyleBackColor = true;
            // 
            // btn_modificar
            // 
            btn_modificar.Location = new Point(70, 61);
            btn_modificar.Name = "btn_modificar";
            btn_modificar.Size = new Size(94, 29);
            btn_modificar.TabIndex = 1;
            btn_modificar.Text = "Modificar";
            btn_modificar.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(70, 96);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 208);
            Controls.Add(gb_Acciones);
            Controls.Add(dgv_cervezas);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgv_cervezas).EndInit();
            gb_Acciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgv_cervezas;
        private GroupBox gb_Acciones;
        private Button button3;
        private Button btn_modificar;
        private Button btn_agregar;
    }
}
