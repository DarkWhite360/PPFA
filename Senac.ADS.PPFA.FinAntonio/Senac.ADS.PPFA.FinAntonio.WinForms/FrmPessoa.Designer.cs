namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    partial class FrmPessoa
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCpf = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtRg = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtDataNascimento = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtCep = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtComplemento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumero = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboCidade = new ReaLTaiizor.Controls.MaterialComboBox();
            cboUf = new ReaLTaiizor.Controls.MaterialComboBox();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            btnListar = new ReaLTaiizor.Controls.MaterialButton();
            btnInativar = new ReaLTaiizor.Controls.MaterialButton();
            btnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            btnNovo = new ReaLTaiizor.Controls.MaterialButton();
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
            txtCodigo.Location = new Point(6, 76);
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
            txtCodigo.Size = new Size(79, 48);
            txtCodigo.TabIndex = 2;
            txtCodigo.TabStop = false;
            txtCodigo.Text = "0";
            txtCodigo.TextAlign = HorizontalAlignment.Left;
            txtCodigo.TrailingIcon = null;
            txtCodigo.UseSystemPasswordChar = false;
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
            txtNome.Location = new Point(6, 139);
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
            txtNome.Size = new Size(603, 48);
            txtNome.TabIndex = 7;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtCpf
            // 
            txtCpf.AllowPromptAsInput = true;
            txtCpf.AnimateReadOnly = false;
            txtCpf.AsciiOnly = false;
            txtCpf.BackgroundImageLayout = ImageLayout.None;
            txtCpf.BeepOnError = false;
            txtCpf.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtCpf.Depth = 0;
            txtCpf.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCpf.HidePromptOnLeave = false;
            txtCpf.HideSelection = true;
            txtCpf.Hint = "CPF";
            txtCpf.InsertKeyMode = InsertKeyMode.Default;
            txtCpf.LeadingIcon = null;
            txtCpf.Location = new Point(6, 211);
            txtCpf.Mask = "000,000,000-00";
            txtCpf.MaxLength = 32767;
            txtCpf.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCpf.Name = "txtCpf";
            txtCpf.PasswordChar = '\0';
            txtCpf.PrefixSuffixText = null;
            txtCpf.PromptChar = '_';
            txtCpf.ReadOnly = false;
            txtCpf.RejectInputOnFirstFailure = false;
            txtCpf.ResetOnPrompt = true;
            txtCpf.ResetOnSpace = true;
            txtCpf.RightToLeft = RightToLeft.No;
            txtCpf.SelectedText = "";
            txtCpf.SelectionLength = 0;
            txtCpf.SelectionStart = 0;
            txtCpf.ShortcutsEnabled = true;
            txtCpf.Size = new Size(159, 48);
            txtCpf.SkipLiterals = true;
            txtCpf.TabIndex = 8;
            txtCpf.TabStop = false;
            txtCpf.Text = "   .   .   -";
            txtCpf.TextAlign = HorizontalAlignment.Left;
            txtCpf.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtCpf.TrailingIcon = null;
            txtCpf.UseSystemPasswordChar = false;
            txtCpf.ValidatingType = null;
            // 
            // txtRg
            // 
            txtRg.AllowPromptAsInput = true;
            txtRg.AnimateReadOnly = false;
            txtRg.AsciiOnly = false;
            txtRg.BackgroundImageLayout = ImageLayout.None;
            txtRg.BeepOnError = false;
            txtRg.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtRg.Depth = 0;
            txtRg.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRg.HidePromptOnLeave = false;
            txtRg.HideSelection = true;
            txtRg.Hint = "RG";
            txtRg.InsertKeyMode = InsertKeyMode.Default;
            txtRg.LeadingIcon = null;
            txtRg.Location = new Point(203, 211);
            txtRg.Mask = "00,000,000-0";
            txtRg.MaxLength = 32767;
            txtRg.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtRg.Name = "txtRg";
            txtRg.PasswordChar = '\0';
            txtRg.PrefixSuffixText = null;
            txtRg.PromptChar = '_';
            txtRg.ReadOnly = false;
            txtRg.RejectInputOnFirstFailure = false;
            txtRg.ResetOnPrompt = true;
            txtRg.ResetOnSpace = true;
            txtRg.RightToLeft = RightToLeft.No;
            txtRg.SelectedText = "";
            txtRg.SelectionLength = 0;
            txtRg.SelectionStart = 0;
            txtRg.ShortcutsEnabled = true;
            txtRg.Size = new Size(121, 48);
            txtRg.SkipLiterals = true;
            txtRg.TabIndex = 9;
            txtRg.TabStop = false;
            txtRg.Text = "  .   .   -";
            txtRg.TextAlign = HorizontalAlignment.Left;
            txtRg.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtRg.TrailingIcon = null;
            txtRg.UseSystemPasswordChar = false;
            txtRg.ValidatingType = null;
            // 
            // txtDataNascimento
            // 
            txtDataNascimento.AllowPromptAsInput = true;
            txtDataNascimento.AnimateReadOnly = false;
            txtDataNascimento.AsciiOnly = false;
            txtDataNascimento.BackgroundImageLayout = ImageLayout.None;
            txtDataNascimento.BeepOnError = false;
            txtDataNascimento.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDataNascimento.Depth = 0;
            txtDataNascimento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataNascimento.HidePromptOnLeave = false;
            txtDataNascimento.HideSelection = true;
            txtDataNascimento.Hint = "Data de Nascimento";
            txtDataNascimento.InsertKeyMode = InsertKeyMode.Default;
            txtDataNascimento.LeadingIcon = null;
            txtDataNascimento.Location = new Point(359, 211);
            txtDataNascimento.Mask = "00/00/0000";
            txtDataNascimento.MaxLength = 32767;
            txtDataNascimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataNascimento.Name = "txtDataNascimento";
            txtDataNascimento.PasswordChar = '\0';
            txtDataNascimento.PrefixSuffixText = null;
            txtDataNascimento.PromptChar = '_';
            txtDataNascimento.ReadOnly = false;
            txtDataNascimento.RejectInputOnFirstFailure = false;
            txtDataNascimento.ResetOnPrompt = true;
            txtDataNascimento.ResetOnSpace = true;
            txtDataNascimento.RightToLeft = RightToLeft.No;
            txtDataNascimento.SelectedText = "";
            txtDataNascimento.SelectionLength = 0;
            txtDataNascimento.SelectionStart = 0;
            txtDataNascimento.ShortcutsEnabled = true;
            txtDataNascimento.Size = new Size(250, 48);
            txtDataNascimento.SkipLiterals = true;
            txtDataNascimento.TabIndex = 10;
            txtDataNascimento.TabStop = false;
            txtDataNascimento.Text = "  /  /";
            txtDataNascimento.TextAlign = HorizontalAlignment.Left;
            txtDataNascimento.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataNascimento.TrailingIcon = null;
            txtDataNascimento.UseSystemPasswordChar = false;
            txtDataNascimento.ValidatingType = null;
            // 
            // txtCep
            // 
            txtCep.AllowPromptAsInput = true;
            txtCep.AnimateReadOnly = false;
            txtCep.AsciiOnly = false;
            txtCep.BackgroundImageLayout = ImageLayout.None;
            txtCep.BeepOnError = false;
            txtCep.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtCep.Depth = 0;
            txtCep.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCep.HidePromptOnLeave = false;
            txtCep.HideSelection = true;
            txtCep.Hint = "CEP";
            txtCep.InsertKeyMode = InsertKeyMode.Default;
            txtCep.LeadingIcon = null;
            txtCep.Location = new Point(327, 387);
            txtCep.Mask = "00,000-000";
            txtCep.MaxLength = 32767;
            txtCep.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCep.Name = "txtCep";
            txtCep.PasswordChar = '\0';
            txtCep.PrefixSuffixText = null;
            txtCep.PromptChar = '_';
            txtCep.ReadOnly = false;
            txtCep.RejectInputOnFirstFailure = false;
            txtCep.ResetOnPrompt = true;
            txtCep.ResetOnSpace = true;
            txtCep.RightToLeft = RightToLeft.No;
            txtCep.SelectedText = "";
            txtCep.SelectionLength = 0;
            txtCep.SelectionStart = 0;
            txtCep.ShortcutsEnabled = true;
            txtCep.Size = new Size(121, 48);
            txtCep.SkipLiterals = true;
            txtCep.TabIndex = 11;
            txtCep.TabStop = false;
            txtCep.Text = "  .   -";
            txtCep.TextAlign = HorizontalAlignment.Left;
            txtCep.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtCep.TrailingIcon = null;
            txtCep.UseSystemPasswordChar = false;
            txtCep.ValidatingType = null;
            // 
            // txtEndereco
            // 
            txtEndereco.AnimateReadOnly = false;
            txtEndereco.AutoCompleteMode = AutoCompleteMode.None;
            txtEndereco.AutoCompleteSource = AutoCompleteSource.None;
            txtEndereco.BackgroundImageLayout = ImageLayout.None;
            txtEndereco.CharacterCasing = CharacterCasing.Normal;
            txtEndereco.Depth = 0;
            txtEndereco.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEndereco.HideSelection = true;
            txtEndereco.Hint = "Endereço";
            txtEndereco.LeadingIcon = null;
            txtEndereco.Location = new Point(6, 308);
            txtEndereco.MaxLength = 32767;
            txtEndereco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEndereco.Name = "txtEndereco";
            txtEndereco.PasswordChar = '\0';
            txtEndereco.PrefixSuffixText = null;
            txtEndereco.ReadOnly = false;
            txtEndereco.RightToLeft = RightToLeft.No;
            txtEndereco.SelectedText = "";
            txtEndereco.SelectionLength = 0;
            txtEndereco.SelectionStart = 0;
            txtEndereco.ShortcutsEnabled = true;
            txtEndereco.Size = new Size(442, 48);
            txtEndereco.TabIndex = 12;
            txtEndereco.TabStop = false;
            txtEndereco.TextAlign = HorizontalAlignment.Left;
            txtEndereco.TrailingIcon = null;
            txtEndereco.UseSystemPasswordChar = false;
            // 
            // txtComplemento
            // 
            txtComplemento.AnimateReadOnly = false;
            txtComplemento.AutoCompleteMode = AutoCompleteMode.None;
            txtComplemento.AutoCompleteSource = AutoCompleteSource.None;
            txtComplemento.BackgroundImageLayout = ImageLayout.None;
            txtComplemento.CharacterCasing = CharacterCasing.Normal;
            txtComplemento.Depth = 0;
            txtComplemento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtComplemento.HideSelection = true;
            txtComplemento.Hint = "Complemento";
            txtComplemento.LeadingIcon = null;
            txtComplemento.Location = new Point(471, 387);
            txtComplemento.MaxLength = 32767;
            txtComplemento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtComplemento.Name = "txtComplemento";
            txtComplemento.PasswordChar = '\0';
            txtComplemento.PrefixSuffixText = null;
            txtComplemento.ReadOnly = false;
            txtComplemento.RightToLeft = RightToLeft.No;
            txtComplemento.SelectedText = "";
            txtComplemento.SelectionLength = 0;
            txtComplemento.SelectionStart = 0;
            txtComplemento.ShortcutsEnabled = true;
            txtComplemento.Size = new Size(138, 48);
            txtComplemento.TabIndex = 13;
            txtComplemento.TabStop = false;
            txtComplemento.TextAlign = HorizontalAlignment.Left;
            txtComplemento.TrailingIcon = null;
            txtComplemento.UseSystemPasswordChar = false;
            // 
            // txtNumero
            // 
            txtNumero.AnimateReadOnly = false;
            txtNumero.AutoCompleteMode = AutoCompleteMode.None;
            txtNumero.AutoCompleteSource = AutoCompleteSource.None;
            txtNumero.BackgroundImageLayout = ImageLayout.None;
            txtNumero.CharacterCasing = CharacterCasing.Normal;
            txtNumero.Depth = 0;
            txtNumero.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumero.HideSelection = true;
            txtNumero.Hint = "Nº";
            txtNumero.LeadingIcon = null;
            txtNumero.Location = new Point(471, 308);
            txtNumero.MaxLength = 32767;
            txtNumero.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumero.Name = "txtNumero";
            txtNumero.PasswordChar = '\0';
            txtNumero.PrefixSuffixText = null;
            txtNumero.ReadOnly = false;
            txtNumero.RightToLeft = RightToLeft.No;
            txtNumero.SelectedText = "";
            txtNumero.SelectionLength = 0;
            txtNumero.SelectionStart = 0;
            txtNumero.ShortcutsEnabled = true;
            txtNumero.Size = new Size(138, 48);
            txtNumero.TabIndex = 14;
            txtNumero.TabStop = false;
            txtNumero.TextAlign = HorizontalAlignment.Left;
            txtNumero.TrailingIcon = null;
            txtNumero.UseSystemPasswordChar = false;
            // 
            // cboCidade
            // 
            cboCidade.AutoResize = false;
            cboCidade.BackColor = Color.FromArgb(255, 255, 255);
            cboCidade.Depth = 0;
            cboCidade.DrawMode = DrawMode.OwnerDrawVariable;
            cboCidade.DropDownHeight = 174;
            cboCidade.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCidade.DropDownWidth = 121;
            cboCidade.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCidade.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCidade.FormattingEnabled = true;
            cboCidade.Hint = "Cidade";
            cboCidade.IntegralHeight = false;
            cboCidade.ItemHeight = 43;
            cboCidade.Location = new Point(6, 386);
            cboCidade.MaxDropDownItems = 4;
            cboCidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCidade.Name = "cboCidade";
            cboCidade.Size = new Size(121, 49);
            cboCidade.StartIndex = 0;
            cboCidade.TabIndex = 15;
            // 
            // cboUf
            // 
            cboUf.AutoResize = false;
            cboUf.BackColor = Color.FromArgb(255, 255, 255);
            cboUf.Depth = 0;
            cboUf.DrawMode = DrawMode.OwnerDrawVariable;
            cboUf.DropDownHeight = 174;
            cboUf.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUf.DropDownWidth = 121;
            cboUf.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboUf.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboUf.FormattingEnabled = true;
            cboUf.Hint = "UF";
            cboUf.IntegralHeight = false;
            cboUf.ItemHeight = 43;
            cboUf.Location = new Point(165, 386);
            cboUf.MaxDropDownItems = 4;
            cboUf.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboUf.Name = "cboUf";
            cboUf.Size = new Size(121, 49);
            cboUf.StartIndex = 0;
            cboUf.TabIndex = 16;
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
            materialCard1.Location = new Point(6, 452);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(603, 106);
            materialCard1.TabIndex = 17;
            // 
            // btnListar
            // 
            btnListar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnListar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnListar.Depth = 0;
            btnListar.HighEmphasis = true;
            btnListar.Icon = null;
            btnListar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnListar.Location = new Point(515, 35);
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
            // FrmPessoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 582);
            Controls.Add(materialCard1);
            Controls.Add(cboUf);
            Controls.Add(cboCidade);
            Controls.Add(txtNumero);
            Controls.Add(txtComplemento);
            Controls.Add(txtEndereco);
            Controls.Add(txtCep);
            Controls.Add(txtDataNascimento);
            Controls.Add(txtRg);
            Controls.Add(txtCpf);
            Controls.Add(txtNome);
            Controls.Add(txtCodigo);
            Name = "FrmPessoa";
            Text = "FrmPessoa";
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtCpf;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtRg;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataNascimento;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtCep;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEndereco;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtComplemento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumero;
        private ReaLTaiizor.Controls.MaterialComboBox cboCidade;
        private ReaLTaiizor.Controls.MaterialComboBox cboUf;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.MaterialButton btnListar;
        private ReaLTaiizor.Controls.MaterialButton btnInativar;
        private ReaLTaiizor.Controls.MaterialButton btnSalvar;
        private ReaLTaiizor.Controls.MaterialButton btnNovo;
    }
}