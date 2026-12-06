namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    partial class FrmContaLista
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            btnFiltrar = new ReaLTaiizor.Controls.MaterialButton();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDigito = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtConta = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtAgencia = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtCodigo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            poisonDataGridView1 = new ReaLTaiizor.Controls.PoisonDataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colPessoa = new DataGridViewTextBoxColumn();
            colDescricao = new DataGridViewTextBoxColumn();
            colAgencia = new DataGridViewTextBoxColumn();
            colConta = new DataGridViewTextBoxColumn();
            colDigito = new DataGridViewTextBoxColumn();
            colInstituicao = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)poisonDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(btnFiltrar);
            materialCard1.Controls.Add(cboStatus);
            materialCard1.Controls.Add(txtDescricao);
            materialCard1.Controls.Add(txtDigito);
            materialCard1.Controls.Add(txtConta);
            materialCard1.Controls.Add(txtAgencia);
            materialCard1.Controls.Add(txtCodigo);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(17, 78);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(774, 149);
            materialCard1.TabIndex = 0;
            materialCard1.Tag = "";
            // 
            // btnFiltrar
            // 
            btnFiltrar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFiltrar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnFiltrar.Depth = 0;
            btnFiltrar.HighEmphasis = true;
            btnFiltrar.Icon = null;
            btnFiltrar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnFiltrar.Location = new Point(599, 93);
            btnFiltrar.Margin = new Padding(4, 6, 4, 6);
            btnFiltrar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.NoAccentTextColor = Color.Empty;
            btnFiltrar.Size = new Size(79, 36);
            btnFiltrar.TabIndex = 8;
            btnFiltrar.Text = "FILTRAR";
            btnFiltrar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnFiltrar.UseAccentColor = false;
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // cboStatus
            // 
            cboStatus.AutoResize = false;
            cboStatus.BackColor = Color.FromArgb(255, 255, 255);
            cboStatus.Depth = 0;
            cboStatus.DrawMode = DrawMode.OwnerDrawVariable;
            cboStatus.DropDownHeight = 174;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.DropDownWidth = 121;
            cboStatus.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboStatus.FormattingEnabled = true;
            cboStatus.Hint = "Status";
            cboStatus.IntegralHeight = false;
            cboStatus.ItemHeight = 43;
            cboStatus.Location = new Point(431, 88);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(152, 49);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 7;
            // 
            // txtDescricao
            // 
            txtDescricao.AnimateReadOnly = false;
            txtDescricao.AutoCompleteMode = AutoCompleteMode.None;
            txtDescricao.AutoCompleteSource = AutoCompleteSource.None;
            txtDescricao.BackgroundImageLayout = ImageLayout.None;
            txtDescricao.CharacterCasing = CharacterCasing.Normal;
            txtDescricao.Depth = 0;
            txtDescricao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDescricao.HideSelection = true;
            txtDescricao.Hint = "Descrição";
            txtDescricao.LeadingIcon = null;
            txtDescricao.Location = new Point(102, 17);
            txtDescricao.MaxLength = 32767;
            txtDescricao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PasswordChar = '\0';
            txtDescricao.PrefixSuffixText = null;
            txtDescricao.ReadOnly = false;
            txtDescricao.RightToLeft = RightToLeft.No;
            txtDescricao.SelectedText = "";
            txtDescricao.SelectionLength = 0;
            txtDescricao.SelectionStart = 0;
            txtDescricao.ShortcutsEnabled = true;
            txtDescricao.Size = new Size(377, 48);
            txtDescricao.TabIndex = 6;
            txtDescricao.TabStop = false;
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
            // 
            // txtDigito
            // 
            txtDigito.AllowPromptAsInput = true;
            txtDigito.AnimateReadOnly = false;
            txtDigito.AsciiOnly = false;
            txtDigito.BackgroundImageLayout = ImageLayout.None;
            txtDigito.BeepOnError = false;
            txtDigito.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDigito.Depth = 0;
            txtDigito.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDigito.HidePromptOnLeave = false;
            txtDigito.HideSelection = true;
            txtDigito.Hint = "Dígito";
            txtDigito.InsertKeyMode = InsertKeyMode.Default;
            txtDigito.LeadingIcon = null;
            txtDigito.Location = new Point(289, 89);
            txtDigito.Mask = "0";
            txtDigito.MaxLength = 32767;
            txtDigito.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDigito.Name = "txtDigito";
            txtDigito.PasswordChar = '\0';
            txtDigito.PrefixSuffixText = null;
            txtDigito.PromptChar = '_';
            txtDigito.ReadOnly = false;
            txtDigito.RejectInputOnFirstFailure = false;
            txtDigito.ResetOnPrompt = true;
            txtDigito.ResetOnSpace = true;
            txtDigito.RightToLeft = RightToLeft.No;
            txtDigito.SelectedText = "";
            txtDigito.SelectionLength = 0;
            txtDigito.SelectionStart = 1;
            txtDigito.ShortcutsEnabled = true;
            txtDigito.Size = new Size(69, 48);
            txtDigito.SkipLiterals = true;
            txtDigito.TabIndex = 5;
            txtDigito.TabStop = false;
            txtDigito.Text = "0";
            txtDigito.TextAlign = HorizontalAlignment.Left;
            txtDigito.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDigito.TrailingIcon = null;
            txtDigito.UseSystemPasswordChar = false;
            txtDigito.ValidatingType = null;
            // 
            // txtConta
            // 
            txtConta.AllowPromptAsInput = true;
            txtConta.AnimateReadOnly = false;
            txtConta.AsciiOnly = false;
            txtConta.BackgroundImageLayout = ImageLayout.None;
            txtConta.BeepOnError = false;
            txtConta.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtConta.Depth = 0;
            txtConta.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtConta.HidePromptOnLeave = false;
            txtConta.HideSelection = true;
            txtConta.Hint = "Conta";
            txtConta.InsertKeyMode = InsertKeyMode.Default;
            txtConta.LeadingIcon = null;
            txtConta.Location = new Point(17, 89);
            txtConta.Mask = "0000000";
            txtConta.MaxLength = 32767;
            txtConta.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtConta.Name = "txtConta";
            txtConta.PasswordChar = '\0';
            txtConta.PrefixSuffixText = null;
            txtConta.PromptChar = '_';
            txtConta.ReadOnly = false;
            txtConta.RejectInputOnFirstFailure = false;
            txtConta.ResetOnPrompt = true;
            txtConta.ResetOnSpace = true;
            txtConta.RightToLeft = RightToLeft.No;
            txtConta.SelectedText = "";
            txtConta.SelectionLength = 0;
            txtConta.SelectionStart = 7;
            txtConta.ShortcutsEnabled = true;
            txtConta.Size = new Size(250, 48);
            txtConta.SkipLiterals = true;
            txtConta.TabIndex = 4;
            txtConta.TabStop = false;
            txtConta.Text = "0000000";
            txtConta.TextAlign = HorizontalAlignment.Left;
            txtConta.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtConta.TrailingIcon = null;
            txtConta.UseSystemPasswordChar = false;
            txtConta.ValidatingType = null;
            // 
            // txtAgencia
            // 
            txtAgencia.AllowPromptAsInput = true;
            txtAgencia.AnimateReadOnly = false;
            txtAgencia.AsciiOnly = false;
            txtAgencia.BackgroundImageLayout = ImageLayout.None;
            txtAgencia.BeepOnError = false;
            txtAgencia.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtAgencia.Depth = 0;
            txtAgencia.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtAgencia.HidePromptOnLeave = false;
            txtAgencia.HideSelection = true;
            txtAgencia.Hint = "Agência";
            txtAgencia.InsertKeyMode = InsertKeyMode.Default;
            txtAgencia.LeadingIcon = null;
            txtAgencia.Location = new Point(507, 17);
            txtAgencia.Mask = "0000-0";
            txtAgencia.MaxLength = 32767;
            txtAgencia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtAgencia.Name = "txtAgencia";
            txtAgencia.PasswordChar = '\0';
            txtAgencia.PrefixSuffixText = null;
            txtAgencia.PromptChar = '_';
            txtAgencia.ReadOnly = false;
            txtAgencia.RejectInputOnFirstFailure = false;
            txtAgencia.ResetOnPrompt = true;
            txtAgencia.ResetOnSpace = true;
            txtAgencia.RightToLeft = RightToLeft.No;
            txtAgencia.SelectedText = "";
            txtAgencia.SelectionLength = 0;
            txtAgencia.SelectionStart = 0;
            txtAgencia.ShortcutsEnabled = true;
            txtAgencia.Size = new Size(250, 48);
            txtAgencia.SkipLiterals = true;
            txtAgencia.TabIndex = 3;
            txtAgencia.TabStop = false;
            txtAgencia.Text = "    -";
            txtAgencia.TextAlign = HorizontalAlignment.Left;
            txtAgencia.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtAgencia.TrailingIcon = null;
            txtAgencia.UseSystemPasswordChar = false;
            txtAgencia.ValidatingType = null;
            // 
            // txtCodigo
            // 
            txtCodigo.AnimateReadOnly = false;
            txtCodigo.AutoCompleteMode = AutoCompleteMode.None;
            txtCodigo.AutoCompleteSource = AutoCompleteSource.None;
            txtCodigo.BackgroundImageLayout = ImageLayout.None;
            txtCodigo.CharacterCasing = CharacterCasing.Normal;
            txtCodigo.Depth = 0;
            txtCodigo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCodigo.HideSelection = true;
            txtCodigo.Hint = "Código";
            txtCodigo.LeadingIcon = null;
            txtCodigo.Location = new Point(17, 17);
            txtCodigo.MaxLength = 32767;
            txtCodigo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PasswordChar = '\0';
            txtCodigo.PrefixSuffixText = null;
            txtCodigo.ReadOnly = false;
            txtCodigo.RightToLeft = RightToLeft.No;
            txtCodigo.SelectedText = "";
            txtCodigo.SelectionLength = 0;
            txtCodigo.SelectionStart = 0;
            txtCodigo.ShortcutsEnabled = true;
            txtCodigo.Size = new Size(79, 48);
            txtCodigo.TabIndex = 1;
            txtCodigo.TabStop = false;
            txtCodigo.Text = "0";
            txtCodigo.TextAlign = HorizontalAlignment.Left;
            txtCodigo.TrailingIcon = null;
            txtCodigo.UseSystemPasswordChar = false;
            // 
            // poisonDataGridView1
            // 
            poisonDataGridView1.AllowUserToResizeRows = false;
            poisonDataGridView1.BackgroundColor = Color.FromArgb(255, 255, 255);
            poisonDataGridView1.BorderStyle = BorderStyle.None;
            poisonDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            poisonDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            poisonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            poisonDataGridView1.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colPessoa, colDescricao, colAgencia, colConta, colDigito, colInstituicao, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            poisonDataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            poisonDataGridView1.EnableHeadersVisualStyles = false;
            poisonDataGridView1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            poisonDataGridView1.GridColor = Color.FromArgb(255, 255, 255);
            poisonDataGridView1.Location = new Point(17, 267);
            poisonDataGridView1.Name = "poisonDataGridView1";
            poisonDataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            poisonDataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            poisonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            poisonDataGridView1.Size = new Size(774, 330);
            poisonDataGridView1.TabIndex = 1;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "#";
            colCodigo.Name = "colCodigo";
            // 
            // colPessoa
            // 
            colPessoa.HeaderText = "Titular";
            colPessoa.Name = "colPessoa";
            // 
            // colDescricao
            // 
            colDescricao.HeaderText = "Descrição";
            colDescricao.Name = "colDescricao";
            // 
            // colAgencia
            // 
            colAgencia.HeaderText = "Agência";
            colAgencia.Name = "colAgencia";
            // 
            // colConta
            // 
            colConta.HeaderText = "Conta";
            colConta.Name = "colConta";
            // 
            // colDigito
            // 
            colDigito.HeaderText = "Dígito";
            colDigito.Name = "colDigito";
            // 
            // colInstituicao
            // 
            colInstituicao.HeaderText = "Instituição";
            colInstituicao.Name = "colInstituicao";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // FrmContaLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 620);
            Controls.Add(poisonDataGridView1);
            Controls.Add(materialCard1);
            Name = "FrmContaLista";
            Text = "FrmContaLista";
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)poisonDataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigo;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtAgencia;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtConta;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDigito;
        private ReaLTaiizor.Controls.MaterialButton btnFiltrar;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.PoisonDataGridView poisonDataGridView1;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colPessoa;
        private DataGridViewTextBoxColumn colDescricao;
        private DataGridViewTextBoxColumn colAgencia;
        private DataGridViewTextBoxColumn colConta;
        private DataGridViewTextBoxColumn colDigito;
        private DataGridViewTextBoxColumn colInstituicao;
        private DataGridViewTextBoxColumn colStatus;
    }
}