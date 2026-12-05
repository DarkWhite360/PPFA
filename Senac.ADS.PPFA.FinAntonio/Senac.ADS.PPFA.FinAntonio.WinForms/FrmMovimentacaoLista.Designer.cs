namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    partial class FrmMovimentacaoLista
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            txtCodigo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCodigoPessoa = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnOpcoes = new ReaLTaiizor.Controls.MaterialButton();
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataMovimentacao = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtDataVencimento = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            btnFiltrar = new ReaLTaiizor.Controls.MaterialButton();
            poisonDataGridView1 = new ReaLTaiizor.Controls.PoisonDataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colCodigoPessoa = new DataGridViewTextBoxColumn();
            colPessoa = new DataGridViewTextBoxColumn();
            colDataMovimentacao = new DataGridViewTextBoxColumn();
            colDataVencimento = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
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
            materialCard1.Controls.Add(txtDataVencimento);
            materialCard1.Controls.Add(txtDataMovimentacao);
            materialCard1.Controls.Add(txtNome);
            materialCard1.Controls.Add(btnOpcoes);
            materialCard1.Controls.Add(txtCodigoPessoa);
            materialCard1.Controls.Add(txtCodigo);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(17, 87);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(911, 151);
            materialCard1.TabIndex = 1;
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
            txtCodigo.Location = new Point(7, 17);
            txtCodigo.MaxLength = 32767;
            txtCodigo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.PasswordChar = '\0';
            txtCodigo.PrefixSuffixText = null;
            txtCodigo.ReadOnly = true;
            txtCodigo.RightToLeft = RightToLeft.No;
            txtCodigo.SelectedText = "";
            txtCodigo.SelectionLength = 0;
            txtCodigo.SelectionStart = 0;
            txtCodigo.ShortcutsEnabled = true;
            txtCodigo.Size = new Size(114, 48);
            txtCodigo.TabIndex = 2;
            txtCodigo.TabStop = false;
            txtCodigo.Text = "0";
            txtCodigo.TextAlign = HorizontalAlignment.Left;
            txtCodigo.TrailingIcon = null;
            txtCodigo.UseSystemPasswordChar = false;
            // 
            // txtCodigoPessoa
            // 
            txtCodigoPessoa.AnimateReadOnly = false;
            txtCodigoPessoa.AutoCompleteMode = AutoCompleteMode.None;
            txtCodigoPessoa.AutoCompleteSource = AutoCompleteSource.None;
            txtCodigoPessoa.BackgroundImageLayout = ImageLayout.None;
            txtCodigoPessoa.CharacterCasing = CharacterCasing.Normal;
            txtCodigoPessoa.Depth = 0;
            txtCodigoPessoa.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCodigoPessoa.HideSelection = true;
            txtCodigoPessoa.Hint = " Código Pessoa";
            txtCodigoPessoa.LeadingIcon = null;
            txtCodigoPessoa.Location = new Point(138, 17);
            txtCodigoPessoa.MaxLength = 32767;
            txtCodigoPessoa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCodigoPessoa.Name = "txtCodigoPessoa";
            txtCodigoPessoa.PasswordChar = '\0';
            txtCodigoPessoa.PrefixSuffixText = null;
            txtCodigoPessoa.ReadOnly = true;
            txtCodigoPessoa.RightToLeft = RightToLeft.No;
            txtCodigoPessoa.SelectedText = "";
            txtCodigoPessoa.SelectionLength = 0;
            txtCodigoPessoa.SelectionStart = 0;
            txtCodigoPessoa.ShortcutsEnabled = true;
            txtCodigoPessoa.Size = new Size(114, 48);
            txtCodigoPessoa.TabIndex = 3;
            txtCodigoPessoa.TabStop = false;
            txtCodigoPessoa.Text = "0";
            txtCodigoPessoa.TextAlign = HorizontalAlignment.Left;
            txtCodigoPessoa.TrailingIcon = null;
            txtCodigoPessoa.UseSystemPasswordChar = false;
            // 
            // btnOpcoes
            // 
            btnOpcoes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOpcoes.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnOpcoes.Depth = 0;
            btnOpcoes.HighEmphasis = true;
            btnOpcoes.Icon = null;
            btnOpcoes.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnOpcoes.Location = new Point(269, 29);
            btnOpcoes.Margin = new Padding(4, 6, 4, 6);
            btnOpcoes.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnOpcoes.Name = "btnOpcoes";
            btnOpcoes.NoAccentTextColor = Color.Empty;
            btnOpcoes.Size = new Size(64, 36);
            btnOpcoes.TabIndex = 25;
            btnOpcoes.Text = "...";
            btnOpcoes.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnOpcoes.UseAccentColor = false;
            btnOpcoes.UseVisualStyleBackColor = true;
            // 
            // txtNome
            // 
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(340, 17);
            txtNome.MaxLength = 32767;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(554, 48);
            txtNome.TabIndex = 26;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtDataMovimentacao
            // 
            txtDataMovimentacao.AllowPromptAsInput = true;
            txtDataMovimentacao.AnimateReadOnly = false;
            txtDataMovimentacao.AsciiOnly = false;
            txtDataMovimentacao.BackgroundImageLayout = ImageLayout.None;
            txtDataMovimentacao.BeepOnError = false;
            txtDataMovimentacao.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDataMovimentacao.Depth = 0;
            txtDataMovimentacao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataMovimentacao.HidePromptOnLeave = false;
            txtDataMovimentacao.HideSelection = true;
            txtDataMovimentacao.Hint = "Data de Movimentação";
            txtDataMovimentacao.InsertKeyMode = InsertKeyMode.Default;
            txtDataMovimentacao.LeadingIcon = null;
            txtDataMovimentacao.Location = new Point(7, 89);
            txtDataMovimentacao.Mask = "00/00/0000";
            txtDataMovimentacao.MaxLength = 32767;
            txtDataMovimentacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataMovimentacao.Name = "txtDataMovimentacao";
            txtDataMovimentacao.PasswordChar = '\0';
            txtDataMovimentacao.PrefixSuffixText = null;
            txtDataMovimentacao.PromptChar = '_';
            txtDataMovimentacao.ReadOnly = false;
            txtDataMovimentacao.RejectInputOnFirstFailure = false;
            txtDataMovimentacao.ResetOnPrompt = true;
            txtDataMovimentacao.ResetOnSpace = true;
            txtDataMovimentacao.RightToLeft = RightToLeft.No;
            txtDataMovimentacao.SelectedText = "";
            txtDataMovimentacao.SelectionLength = 0;
            txtDataMovimentacao.SelectionStart = 0;
            txtDataMovimentacao.ShortcutsEnabled = true;
            txtDataMovimentacao.Size = new Size(158, 48);
            txtDataMovimentacao.SkipLiterals = true;
            txtDataMovimentacao.TabIndex = 28;
            txtDataMovimentacao.TabStop = false;
            txtDataMovimentacao.Text = "  /  /";
            txtDataMovimentacao.TextAlign = HorizontalAlignment.Left;
            txtDataMovimentacao.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataMovimentacao.TrailingIcon = null;
            txtDataMovimentacao.UseSystemPasswordChar = false;
            txtDataMovimentacao.ValidatingType = null;
            // 
            // txtDataVencimento
            // 
            txtDataVencimento.AllowPromptAsInput = true;
            txtDataVencimento.AnimateReadOnly = false;
            txtDataVencimento.AsciiOnly = false;
            txtDataVencimento.BackgroundImageLayout = ImageLayout.None;
            txtDataVencimento.BeepOnError = false;
            txtDataVencimento.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDataVencimento.Depth = 0;
            txtDataVencimento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataVencimento.HidePromptOnLeave = false;
            txtDataVencimento.HideSelection = true;
            txtDataVencimento.Hint = "Data de Vencimento";
            txtDataVencimento.InsertKeyMode = InsertKeyMode.Default;
            txtDataVencimento.LeadingIcon = null;
            txtDataVencimento.Location = new Point(186, 89);
            txtDataVencimento.Mask = "00/00/0000";
            txtDataVencimento.MaxLength = 32767;
            txtDataVencimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataVencimento.Name = "txtDataVencimento";
            txtDataVencimento.PasswordChar = '\0';
            txtDataVencimento.PrefixSuffixText = null;
            txtDataVencimento.PromptChar = '_';
            txtDataVencimento.ReadOnly = false;
            txtDataVencimento.RejectInputOnFirstFailure = false;
            txtDataVencimento.ResetOnPrompt = true;
            txtDataVencimento.ResetOnSpace = true;
            txtDataVencimento.RightToLeft = RightToLeft.No;
            txtDataVencimento.SelectedText = "";
            txtDataVencimento.SelectionLength = 0;
            txtDataVencimento.SelectionStart = 0;
            txtDataVencimento.ShortcutsEnabled = true;
            txtDataVencimento.Size = new Size(138, 48);
            txtDataVencimento.SkipLiterals = true;
            txtDataVencimento.TabIndex = 29;
            txtDataVencimento.TabStop = false;
            txtDataVencimento.Text = "  /  /";
            txtDataVencimento.TextAlign = HorizontalAlignment.Left;
            txtDataVencimento.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataVencimento.TrailingIcon = null;
            txtDataVencimento.UseSystemPasswordChar = false;
            txtDataVencimento.ValidatingType = null;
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
            cboStatus.Location = new Point(350, 88);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(152, 49);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 30;
            // 
            // btnFiltrar
            // 
            btnFiltrar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFiltrar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnFiltrar.Depth = 0;
            btnFiltrar.HighEmphasis = true;
            btnFiltrar.Icon = null;
            btnFiltrar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnFiltrar.Location = new Point(814, 101);
            btnFiltrar.Margin = new Padding(4, 6, 4, 6);
            btnFiltrar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.NoAccentTextColor = Color.Empty;
            btnFiltrar.Size = new Size(79, 36);
            btnFiltrar.TabIndex = 31;
            btnFiltrar.Text = "FILTRAR";
            btnFiltrar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnFiltrar.UseAccentColor = false;
            btnFiltrar.UseVisualStyleBackColor = true;
            // 
            // poisonDataGridView1
            // 
            poisonDataGridView1.AllowUserToResizeRows = false;
            poisonDataGridView1.BackgroundColor = Color.FromArgb(255, 255, 255);
            poisonDataGridView1.BorderStyle = BorderStyle.None;
            poisonDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
            poisonDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            poisonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            poisonDataGridView1.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colCodigoPessoa, colPessoa, colDataMovimentacao, colDataVencimento, colValor, colStatus });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            poisonDataGridView1.DefaultCellStyle = dataGridViewCellStyle5;
            poisonDataGridView1.EnableHeadersVisualStyles = false;
            poisonDataGridView1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            poisonDataGridView1.GridColor = Color.FromArgb(255, 255, 255);
            poisonDataGridView1.Location = new Point(17, 272);
            poisonDataGridView1.Name = "poisonDataGridView1";
            poisonDataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            poisonDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            poisonDataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            poisonDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            poisonDataGridView1.Size = new Size(911, 229);
            poisonDataGridView1.TabIndex = 2;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "#";
            colCodigo.Name = "colCodigo";
            // 
            // colCodigoPessoa
            // 
            colCodigoPessoa.HeaderText = "Cód. Pessoa";
            colCodigoPessoa.Name = "colCodigoPessoa";
            // 
            // colPessoa
            // 
            colPessoa.HeaderText = "Pessoa";
            colPessoa.Name = "colPessoa";
            // 
            // colDataMovimentacao
            // 
            colDataMovimentacao.HeaderText = "Data Movimen.";
            colDataMovimentacao.Name = "colDataMovimentacao";
            // 
            // colDataVencimento
            // 
            colDataVencimento.HeaderText = "Data Vcto";
            colDataVencimento.Name = "colDataVencimento";
            // 
            // colValor
            // 
            colValor.HeaderText = "Valor";
            colValor.Name = "colValor";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // FrmMovimentacaoLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 528);
            Controls.Add(poisonDataGridView1);
            Controls.Add(materialCard1);
            Name = "FrmMovimentacaoLista";
            Text = "FrmMovimentacaoLista";
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)poisonDataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigoPessoa;
        private ReaLTaiizor.Controls.MaterialButton btnOpcoes;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataMovimentacao;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataVencimento;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialButton btnFiltrar;
        private ReaLTaiizor.Controls.PoisonDataGridView poisonDataGridView1;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colCodigoPessoa;
        private DataGridViewTextBoxColumn colPessoa;
        private DataGridViewTextBoxColumn colDataMovimentacao;
        private DataGridViewTextBoxColumn colDataVencimento;
        private DataGridViewTextBoxColumn colValor;
        private DataGridViewTextBoxColumn colStatus;
    }
}