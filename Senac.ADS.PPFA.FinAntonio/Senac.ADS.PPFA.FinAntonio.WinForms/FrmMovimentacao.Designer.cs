namespace Senac.ADS.PPFA.FinAntonio.WinForms
{
    partial class FrmMovimentacao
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
            txtCodigo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCodigoPessoa = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnOpcoes = new ReaLTaiizor.Controls.MaterialButton();
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataMovimentacao = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtDataVencimento = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            txtValor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            ckbQuitado = new ReaLTaiizor.Controls.MaterialCheckBox();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            dtgMovimentacao = new ReaLTaiizor.Controls.PoisonDataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colConta = new DataGridViewTextBoxColumn();
            colFormaPagamento = new DataGridViewTextBoxColumn();
            colDataPagemento = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            btnMenos = new ReaLTaiizor.Controls.MaterialButton();
            btnMais = new ReaLTaiizor.Controls.MaterialButton();
            txtValorPagamento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDataPagamento = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            cboFormaPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            cboConta = new ReaLTaiizor.Controls.MaterialComboBox();
            materialCard2 = new ReaLTaiizor.Controls.MaterialCard();
            btnListar = new ReaLTaiizor.Controls.MaterialButton();
            btnInativar = new ReaLTaiizor.Controls.MaterialButton();
            btnSalvar = new ReaLTaiizor.Controls.MaterialButton();
            btnNovo = new ReaLTaiizor.Controls.MaterialButton();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgMovimentacao).BeginInit();
            materialCard2.SuspendLayout();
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
            txtCodigo.Location = new Point(18, 84);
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
            txtCodigo.TabIndex = 1;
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
            txtCodigoPessoa.Location = new Point(18, 158);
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
            txtCodigoPessoa.TabIndex = 2;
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
            btnOpcoes.Location = new Point(150, 170);
            btnOpcoes.Margin = new Padding(4, 6, 4, 6);
            btnOpcoes.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnOpcoes.Name = "btnOpcoes";
            btnOpcoes.NoAccentTextColor = Color.Empty;
            btnOpcoes.Size = new Size(64, 36);
            btnOpcoes.TabIndex = 24;
            btnOpcoes.Text = "...";
            btnOpcoes.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnOpcoes.UseAccentColor = false;
            btnOpcoes.UseVisualStyleBackColor = true;
            btnOpcoes.Click += btnOpcoes_Click;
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
            txtNome.Location = new Point(246, 158);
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
            txtNome.TabIndex = 25;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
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
            txtDescricao.Location = new Point(18, 229);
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
            txtDescricao.Size = new Size(831, 48);
            txtDescricao.TabIndex = 26;
            txtDescricao.TabStop = false;
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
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
            txtDataMovimentacao.Location = new Point(18, 302);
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
            txtDataMovimentacao.TabIndex = 27;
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
            txtDataVencimento.Location = new Point(207, 302);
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
            txtDataVencimento.TabIndex = 28;
            txtDataVencimento.TabStop = false;
            txtDataVencimento.Text = "  /  /";
            txtDataVencimento.TextAlign = HorizontalAlignment.Left;
            txtDataVencimento.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataVencimento.TrailingIcon = null;
            txtDataVencimento.UseSystemPasswordChar = false;
            txtDataVencimento.ValidatingType = null;
            // 
            // txtValor
            // 
            txtValor.AnimateReadOnly = false;
            txtValor.AutoCompleteMode = AutoCompleteMode.None;
            txtValor.AutoCompleteSource = AutoCompleteSource.None;
            txtValor.BackgroundImageLayout = ImageLayout.None;
            txtValor.CharacterCasing = CharacterCasing.Normal;
            txtValor.Depth = 0;
            txtValor.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValor.HideSelection = true;
            txtValor.Hint = "Valor";
            txtValor.LeadingIcon = null;
            txtValor.Location = new Point(385, 302);
            txtValor.MaxLength = 32767;
            txtValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValor.Name = "txtValor";
            txtValor.PasswordChar = '\0';
            txtValor.PrefixSuffixText = null;
            txtValor.ReadOnly = false;
            txtValor.RightToLeft = RightToLeft.No;
            txtValor.SelectedText = "";
            txtValor.SelectionLength = 0;
            txtValor.SelectionStart = 0;
            txtValor.ShortcutsEnabled = true;
            txtValor.Size = new Size(163, 48);
            txtValor.TabIndex = 29;
            txtValor.TabStop = false;
            txtValor.TextAlign = HorizontalAlignment.Left;
            txtValor.TrailingIcon = null;
            txtValor.UseSystemPasswordChar = false;
            // 
            // ckbQuitado
            // 
            ckbQuitado.AutoSize = true;
            ckbQuitado.Depth = 0;
            ckbQuitado.Location = new Point(740, 313);
            ckbQuitado.Margin = new Padding(0);
            ckbQuitado.MouseLocation = new Point(-1, -1);
            ckbQuitado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            ckbQuitado.Name = "ckbQuitado";
            ckbQuitado.ReadOnly = false;
            ckbQuitado.Ripple = true;
            ckbQuitado.Size = new Size(91, 37);
            ckbQuitado.TabIndex = 30;
            ckbQuitado.Text = "Quitado";
            ckbQuitado.UseAccentColor = false;
            ckbQuitado.UseVisualStyleBackColor = true;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(dtgMovimentacao);
            materialCard1.Controls.Add(btnMenos);
            materialCard1.Controls.Add(btnMais);
            materialCard1.Controls.Add(txtValorPagamento);
            materialCard1.Controls.Add(txtDataPagamento);
            materialCard1.Controls.Add(cboFormaPagamento);
            materialCard1.Controls.Add(cboConta);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(18, 367);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(831, 297);
            materialCard1.TabIndex = 31;
            // 
            // dtgMovimentacao
            // 
            dtgMovimentacao.AllowUserToResizeRows = false;
            dtgMovimentacao.BackgroundColor = Color.FromArgb(255, 255, 255);
            dtgMovimentacao.BorderStyle = BorderStyle.None;
            dtgMovimentacao.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dtgMovimentacao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgMovimentacao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgMovimentacao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgMovimentacao.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colConta, colFormaPagamento, colDataPagemento, colValor });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtgMovimentacao.DefaultCellStyle = dataGridViewCellStyle2;
            dtgMovimentacao.EnableHeadersVisualStyles = false;
            dtgMovimentacao.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dtgMovimentacao.GridColor = Color.FromArgb(255, 255, 255);
            dtgMovimentacao.Location = new Point(16, 75);
            dtgMovimentacao.Name = "dtgMovimentacao";
            dtgMovimentacao.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dtgMovimentacao.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dtgMovimentacao.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dtgMovimentacao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgMovimentacao.Size = new Size(797, 205);
            dtgMovimentacao.TabIndex = 33;
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "#";
            colCodigo.Name = "colCodigo";
            // 
            // colConta
            // 
            colConta.HeaderText = "Conta";
            colConta.Name = "colConta";
            // 
            // colFormaPagamento
            // 
            colFormaPagamento.HeaderText = "Forma de Pagamento";
            colFormaPagamento.Name = "colFormaPagamento";
            // 
            // colDataPagemento
            // 
            colDataPagemento.HeaderText = "Data";
            colDataPagemento.Name = "colDataPagemento";
            // 
            // colValor
            // 
            colValor.HeaderText = " Valor";
            colValor.Name = "colValor";
            // 
            // btnMenos
            // 
            btnMenos.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMenos.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnMenos.Depth = 0;
            btnMenos.HighEmphasis = true;
            btnMenos.Icon = null;
            btnMenos.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnMenos.Location = new Point(749, 30);
            btnMenos.Margin = new Padding(4, 6, 4, 6);
            btnMenos.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnMenos.Name = "btnMenos";
            btnMenos.NoAccentTextColor = Color.Empty;
            btnMenos.Size = new Size(64, 36);
            btnMenos.TabIndex = 32;
            btnMenos.Text = "-";
            btnMenos.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnMenos.UseAccentColor = false;
            btnMenos.UseVisualStyleBackColor = true;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnMais
            // 
            btnMais.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMais.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnMais.Depth = 0;
            btnMais.HighEmphasis = true;
            btnMais.Icon = null;
            btnMais.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnMais.Location = new Point(663, 30);
            btnMais.Margin = new Padding(4, 6, 4, 6);
            btnMais.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnMais.Name = "btnMais";
            btnMais.NoAccentTextColor = Color.Empty;
            btnMais.Size = new Size(64, 36);
            btnMais.TabIndex = 31;
            btnMais.Text = "+";
            btnMais.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnMais.UseAccentColor = false;
            btnMais.UseVisualStyleBackColor = true;
            btnMais.Click += btnMais_Click;
            // 
            // txtValorPagamento
            // 
            txtValorPagamento.AnimateReadOnly = false;
            txtValorPagamento.AutoCompleteMode = AutoCompleteMode.None;
            txtValorPagamento.AutoCompleteSource = AutoCompleteSource.None;
            txtValorPagamento.BackgroundImageLayout = ImageLayout.None;
            txtValorPagamento.CharacterCasing = CharacterCasing.Normal;
            txtValorPagamento.Depth = 0;
            txtValorPagamento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorPagamento.HideSelection = true;
            txtValorPagamento.Hint = "Valor";
            txtValorPagamento.LeadingIcon = null;
            txtValorPagamento.Location = new Point(481, 18);
            txtValorPagamento.MaxLength = 32767;
            txtValorPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorPagamento.Name = "txtValorPagamento";
            txtValorPagamento.PasswordChar = '\0';
            txtValorPagamento.PrefixSuffixText = null;
            txtValorPagamento.ReadOnly = false;
            txtValorPagamento.RightToLeft = RightToLeft.No;
            txtValorPagamento.SelectedText = "";
            txtValorPagamento.SelectionLength = 0;
            txtValorPagamento.SelectionStart = 0;
            txtValorPagamento.ShortcutsEnabled = true;
            txtValorPagamento.Size = new Size(163, 48);
            txtValorPagamento.TabIndex = 30;
            txtValorPagamento.TabStop = false;
            txtValorPagamento.TextAlign = HorizontalAlignment.Left;
            txtValorPagamento.TrailingIcon = null;
            txtValorPagamento.UseSystemPasswordChar = false;
            // 
            // txtDataPagamento
            // 
            txtDataPagamento.AllowPromptAsInput = true;
            txtDataPagamento.AnimateReadOnly = false;
            txtDataPagamento.AsciiOnly = false;
            txtDataPagamento.BackgroundImageLayout = ImageLayout.None;
            txtDataPagamento.BeepOnError = false;
            txtDataPagamento.CutCopyMaskFormat = MaskFormat.IncludeLiterals;
            txtDataPagamento.Depth = 0;
            txtDataPagamento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDataPagamento.HidePromptOnLeave = false;
            txtDataPagamento.HideSelection = true;
            txtDataPagamento.Hint = "Data de Pagamento";
            txtDataPagamento.InsertKeyMode = InsertKeyMode.Default;
            txtDataPagamento.LeadingIcon = null;
            txtDataPagamento.Location = new Point(317, 18);
            txtDataPagamento.Mask = "00/00/0000";
            txtDataPagamento.MaxLength = 32767;
            txtDataPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDataPagamento.Name = "txtDataPagamento";
            txtDataPagamento.PasswordChar = '\0';
            txtDataPagamento.PrefixSuffixText = null;
            txtDataPagamento.PromptChar = '_';
            txtDataPagamento.ReadOnly = false;
            txtDataPagamento.RejectInputOnFirstFailure = false;
            txtDataPagamento.ResetOnPrompt = true;
            txtDataPagamento.ResetOnSpace = true;
            txtDataPagamento.RightToLeft = RightToLeft.No;
            txtDataPagamento.SelectedText = "";
            txtDataPagamento.SelectionLength = 0;
            txtDataPagamento.SelectionStart = 0;
            txtDataPagamento.ShortcutsEnabled = true;
            txtDataPagamento.Size = new Size(158, 48);
            txtDataPagamento.SkipLiterals = true;
            txtDataPagamento.TabIndex = 28;
            txtDataPagamento.TabStop = false;
            txtDataPagamento.Text = "  /  /";
            txtDataPagamento.TextAlign = HorizontalAlignment.Left;
            txtDataPagamento.TextMaskFormat = MaskFormat.IncludeLiterals;
            txtDataPagamento.TrailingIcon = null;
            txtDataPagamento.UseSystemPasswordChar = false;
            txtDataPagamento.ValidatingType = null;
            // 
            // cboFormaPagamento
            // 
            cboFormaPagamento.AutoResize = false;
            cboFormaPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboFormaPagamento.Depth = 0;
            cboFormaPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboFormaPagamento.DropDownHeight = 174;
            cboFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormaPagamento.DropDownWidth = 121;
            cboFormaPagamento.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFormaPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFormaPagamento.FormattingEnabled = true;
            cboFormaPagamento.Hint = "Forma Pgto";
            cboFormaPagamento.IntegralHeight = false;
            cboFormaPagamento.ItemHeight = 43;
            cboFormaPagamento.Location = new Point(167, 16);
            cboFormaPagamento.MaxDropDownItems = 4;
            cboFormaPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(121, 49);
            cboFormaPagamento.StartIndex = 0;
            cboFormaPagamento.TabIndex = 1;
            // 
            // cboConta
            // 
            cboConta.AutoResize = false;
            cboConta.BackColor = Color.FromArgb(255, 255, 255);
            cboConta.Depth = 0;
            cboConta.DrawMode = DrawMode.OwnerDrawVariable;
            cboConta.DropDownHeight = 174;
            cboConta.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConta.DropDownWidth = 121;
            cboConta.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboConta.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboConta.FormattingEnabled = true;
            cboConta.Hint = "Conta";
            cboConta.IntegralHeight = false;
            cboConta.ItemHeight = 43;
            cboConta.Location = new Point(17, 16);
            cboConta.MaxDropDownItems = 4;
            cboConta.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboConta.Name = "cboConta";
            cboConta.Size = new Size(121, 49);
            cboConta.StartIndex = 0;
            cboConta.TabIndex = 0;
            // 
            // materialCard2
            // 
            materialCard2.BackColor = Color.FromArgb(255, 255, 255);
            materialCard2.Controls.Add(btnListar);
            materialCard2.Controls.Add(btnInativar);
            materialCard2.Controls.Add(btnSalvar);
            materialCard2.Controls.Add(btnNovo);
            materialCard2.Depth = 0;
            materialCard2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard2.Location = new Point(18, 685);
            materialCard2.Margin = new Padding(14);
            materialCard2.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard2.Name = "materialCard2";
            materialCard2.Padding = new Padding(14);
            materialCard2.Size = new Size(603, 106);
            materialCard2.TabIndex = 32;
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
            // FrmMovimentacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(929, 902);
            Controls.Add(materialCard2);
            Controls.Add(materialCard1);
            Controls.Add(ckbQuitado);
            Controls.Add(txtValor);
            Controls.Add(txtDataVencimento);
            Controls.Add(txtDataMovimentacao);
            Controls.Add(txtDescricao);
            Controls.Add(txtNome);
            Controls.Add(btnOpcoes);
            Controls.Add(txtCodigoPessoa);
            Controls.Add(txtCodigo);
            Name = "FrmMovimentacao";
            Text = "FormMovimentacao";
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgMovimentacao).EndInit();
            materialCard2.ResumeLayout(false);
            materialCard2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MaskedTextBox maskedTextBox2;
        private MaskedTextBox maskedTextBox3;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCodigoPessoa;
        private ReaLTaiizor.Controls.MaterialButton btnOpcoes;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataMovimentacao;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataVencimento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValor;
        private ReaLTaiizor.Controls.MaterialCheckBox ckbQuitado;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.PoisonDataGridView dtgMovimentacao;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colConta;
        private DataGridViewTextBoxColumn colFormaPagamento;
        private DataGridViewTextBoxColumn colDataPagemento;
        private DataGridViewTextBoxColumn colValor;
        private ReaLTaiizor.Controls.MaterialButton btnMenos;
        private ReaLTaiizor.Controls.MaterialButton btnMais;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorPagamento;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtDataPagamento;
        private ReaLTaiizor.Controls.MaterialComboBox cboFormaPagamento;
        private ReaLTaiizor.Controls.MaterialComboBox cboConta;
        private ReaLTaiizor.Controls.MaterialCard materialCard2;
        private ReaLTaiizor.Controls.MaterialButton btnListar;
        private ReaLTaiizor.Controls.MaterialButton btnInativar;
        private ReaLTaiizor.Controls.MaterialButton btnSalvar;
        private ReaLTaiizor.Controls.MaterialButton btnNovo;
    }
}