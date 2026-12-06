namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    partial class FrmConta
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
            txtCodigo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtAgencia = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtConta = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtDigito = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            cboInstituicao = new ReaLTaiizor.Controls.MaterialComboBox();
            txtSaldoInicial = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtGerente = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            btnListar = new ReaLTaiizor.Controls.MaterialButton();
            btnInativar = new ReaLTaiizor.Controls.MaterialButton();
            btnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            btnNovo = new ReaLTaiizor.Controls.MaterialButton();
            cboPessoa = new ReaLTaiizor.Controls.MaterialComboBox();
            materialCard1.SuspendLayout();
            SuspendLayout();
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
            txtCodigo.Location = new Point(6, 67);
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
            txtCodigo.Size = new Size(250, 48);
            txtCodigo.TabIndex = 0;
            txtCodigo.TabStop = false;
            txtCodigo.Text = "0";
            txtCodigo.TextAlign = HorizontalAlignment.Left;
            txtCodigo.TrailingIcon = null;
            txtCodigo.UseSystemPasswordChar = false;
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
            txtDescricao.Location = new Point(6, 130);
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
            txtDescricao.Size = new Size(894, 48);
            txtDescricao.TabIndex = 1;
            txtDescricao.TabStop = false;
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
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
            txtAgencia.Location = new Point(6, 202);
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
            txtAgencia.TabIndex = 2;
            txtAgencia.TabStop = false;
            txtAgencia.Text = "    -";
            txtAgencia.TextAlign = HorizontalAlignment.Left;
            txtAgencia.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtAgencia.TrailingIcon = null;
            txtAgencia.UseSystemPasswordChar = false;
            txtAgencia.ValidatingType = null;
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
            txtConta.Location = new Point(273, 202);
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
            txtConta.TabIndex = 3;
            txtConta.TabStop = false;
            txtConta.Text = "0000000";
            txtConta.TextAlign = HorizontalAlignment.Left;
            txtConta.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtConta.TrailingIcon = null;
            txtConta.UseSystemPasswordChar = false;
            txtConta.ValidatingType = null;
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
            txtDigito.Location = new Point(546, 202);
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
            txtDigito.TabIndex = 4;
            txtDigito.TabStop = false;
            txtDigito.Text = "0";
            txtDigito.TextAlign = HorizontalAlignment.Left;
            txtDigito.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDigito.TrailingIcon = null;
            txtDigito.UseSystemPasswordChar = false;
            txtDigito.ValidatingType = null;
            // 
            // cboInstituicao
            // 
            cboInstituicao.AutoResize = false;
            cboInstituicao.BackColor = Color.FromArgb(255, 255, 255);
            cboInstituicao.Depth = 0;
            cboInstituicao.DrawMode = DrawMode.OwnerDrawVariable;
            cboInstituicao.DropDownHeight = 174;
            cboInstituicao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboInstituicao.DropDownWidth = 121;
            cboInstituicao.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboInstituicao.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboInstituicao.FormattingEnabled = true;
            cboInstituicao.Hint = "Instituição";
            cboInstituicao.IntegralHeight = false;
            cboInstituicao.ItemHeight = 43;
            cboInstituicao.Location = new Point(648, 202);
            cboInstituicao.MaxDropDownItems = 4;
            cboInstituicao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboInstituicao.Name = "cboInstituicao";
            cboInstituicao.Size = new Size(252, 49);
            cboInstituicao.StartIndex = 0;
            cboInstituicao.TabIndex = 5;
            // 
            // txtSaldoInicial
            // 
            txtSaldoInicial.AnimateReadOnly = false;
            txtSaldoInicial.AutoCompleteMode = AutoCompleteMode.None;
            txtSaldoInicial.AutoCompleteSource = AutoCompleteSource.None;
            txtSaldoInicial.BackgroundImageLayout = ImageLayout.None;
            txtSaldoInicial.CharacterCasing = CharacterCasing.Normal;
            txtSaldoInicial.Depth = 0;
            txtSaldoInicial.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSaldoInicial.HideSelection = true;
            txtSaldoInicial.Hint = "Saldo Inicial";
            txtSaldoInicial.LeadingIcon = null;
            txtSaldoInicial.Location = new Point(6, 285);
            txtSaldoInicial.MaxLength = 32767;
            txtSaldoInicial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtSaldoInicial.Name = "txtSaldoInicial";
            txtSaldoInicial.PasswordChar = '\0';
            txtSaldoInicial.PrefixSuffixText = null;
            txtSaldoInicial.ReadOnly = false;
            txtSaldoInicial.RightToLeft = RightToLeft.No;
            txtSaldoInicial.SelectedText = "";
            txtSaldoInicial.SelectionLength = 0;
            txtSaldoInicial.SelectionStart = 0;
            txtSaldoInicial.ShortcutsEnabled = true;
            txtSaldoInicial.Size = new Size(250, 48);
            txtSaldoInicial.TabIndex = 6;
            txtSaldoInicial.TabStop = false;
            txtSaldoInicial.TextAlign = HorizontalAlignment.Left;
            txtSaldoInicial.TrailingIcon = null;
            txtSaldoInicial.UseSystemPasswordChar = false;
            // 
            // txtGerente
            // 
            txtGerente.AnimateReadOnly = false;
            txtGerente.AutoCompleteMode = AutoCompleteMode.None;
            txtGerente.AutoCompleteSource = AutoCompleteSource.None;
            txtGerente.BackgroundImageLayout = ImageLayout.None;
            txtGerente.CharacterCasing = CharacterCasing.Normal;
            txtGerente.Depth = 0;
            txtGerente.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtGerente.HideSelection = true;
            txtGerente.Hint = "Gerente da Conta";
            txtGerente.LeadingIcon = null;
            txtGerente.Location = new Point(273, 285);
            txtGerente.MaxLength = 32767;
            txtGerente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtGerente.Name = "txtGerente";
            txtGerente.PasswordChar = '\0';
            txtGerente.PrefixSuffixText = null;
            txtGerente.ReadOnly = false;
            txtGerente.RightToLeft = RightToLeft.No;
            txtGerente.SelectedText = "";
            txtGerente.SelectionLength = 0;
            txtGerente.SelectionStart = 0;
            txtGerente.ShortcutsEnabled = true;
            txtGerente.Size = new Size(627, 48);
            txtGerente.TabIndex = 7;
            txtGerente.TabStop = false;
            txtGerente.TextAlign = HorizontalAlignment.Left;
            txtGerente.TrailingIcon = null;
            txtGerente.UseSystemPasswordChar = false;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(btnListar);
            materialCard1.Controls.Add(btnInativar);
            materialCard1.Controls.Add(btnSalvar);
            materialCard1.Controls.Add(btnNovo);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(6, 361);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(894, 106);
            materialCard1.TabIndex = 8;
            // 
            // btnListar
            // 
            btnListar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnListar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnListar.Depth = 0;
            btnListar.HighEmphasis = true;
            btnListar.Icon = null;
            btnListar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnListar.Location = new Point(806, 35);
            btnListar.Margin = new Padding(4, 6, 4, 6);
            btnListar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnListar.Name = "btnListar";
            btnListar.NoAccentTextColor = Color.Empty;
            btnListar.Size = new Size(70, 36);
            btnListar.TabIndex = 3;
            btnListar.Text = "Listar";
            btnListar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnListar.UseAccentColor = false;
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // btnInativar
            // 
            btnInativar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInativar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnInativar.Depth = 0;
            btnInativar.HighEmphasis = true;
            btnInativar.Icon = null;
            btnInativar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnInativar.Location = new Point(237, 35);
            btnInativar.Margin = new Padding(4, 6, 4, 6);
            btnInativar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnInativar.Name = "btnInativar";
            btnInativar.NoAccentTextColor = Color.Empty;
            btnInativar.Size = new Size(87, 36);
            btnInativar.TabIndex = 2;
            btnInativar.Text = "INATIVAR";
            btnInativar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnInativar.UseAccentColor = false;
            btnInativar.UseVisualStyleBackColor = true;
            btnInativar.Click += btnInativar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSalvar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSalvar.Depth = 0;
            btnSalvar.HighEmphasis = true;
            btnSalvar.Icon = null;
            btnSalvar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnSalvar.Location = new Point(120, 35);
            btnSalvar.Margin = new Padding(4, 6, 4, 6);
            btnSalvar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnSalvar.Name = "btnSalvar";
            btnSalvar.NoAccentTextColor = Color.Empty;
            btnSalvar.Size = new Size(76, 36);
            btnSalvar.TabIndex = 1;
            btnSalvar.Text = "SALVAR";
            btnSalvar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSalvar.UseAccentColor = false;
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnNovo
            // 
            btnNovo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNovo.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnNovo.Depth = 0;
            btnNovo.HighEmphasis = true;
            btnNovo.Icon = null;
            btnNovo.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnNovo.Location = new Point(18, 35);
            btnNovo.Margin = new Padding(4, 6, 4, 6);
            btnNovo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnNovo.Name = "btnNovo";
            btnNovo.NoAccentTextColor = Color.Empty;
            btnNovo.Size = new Size(64, 36);
            btnNovo.TabIndex = 0;
            btnNovo.Text = "NOVO";
            btnNovo.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnNovo.UseAccentColor = false;
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // cboPessoa
            // 
            cboPessoa.AutoResize = false;
            cboPessoa.BackColor = Color.FromArgb(255, 255, 255);
            cboPessoa.Depth = 0;
            cboPessoa.DrawMode = DrawMode.OwnerDrawVariable;
            cboPessoa.DropDownHeight = 174;
            cboPessoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPessoa.DropDownWidth = 121;
            cboPessoa.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboPessoa.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboPessoa.FormattingEnabled = true;
            cboPessoa.Hint = "Titular da Conta";
            cboPessoa.IntegralHeight = false;
            cboPessoa.ItemHeight = 43;
            cboPessoa.Location = new Point(274, 68);
            cboPessoa.MaxDropDownItems = 4;
            cboPessoa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboPessoa.Name = "cboPessoa";
            cboPessoa.Size = new Size(167, 49);
            cboPessoa.StartIndex = 0;
            cboPessoa.TabIndex = 9;
            // 
            // FrmConta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 520);
            Controls.Add(cboPessoa);
            Controls.Add(materialCard1);
            Controls.Add(txtGerente);
            Controls.Add(txtSaldoInicial);
            Controls.Add(cboInstituicao);
            Controls.Add(txtDigito);
            Controls.Add(txtConta);
            Controls.Add(txtAgencia);
            Controls.Add(txtDescricao);
            Controls.Add(txtCodigo);
            Name = "FrmConta";
            Text = "FrmConta";
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtAgencia;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtConta;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDigito;
        private ReaLTaiizor.Controls.MaterialComboBox cboInstituicao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtSaldoInicial;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtGerente;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.MaterialButton btnListar;
        private ReaLTaiizor.Controls.MaterialButton btnInativar;
        private ReaLTaiizor.Controls.MaterialButton btnSalvar;
        private ReaLTaiizor.Controls.MaterialButton btnNovo;
        private ReaLTaiizor.Controls.MaterialComboBox cboPessoa;
    }
}