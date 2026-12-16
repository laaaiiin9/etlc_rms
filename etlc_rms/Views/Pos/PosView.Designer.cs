namespace etlc_rms.Views.Pos
{
    partial class PosView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlShiftBar;
        private etlc_rms.Controls.StatusBadge badgeShift;
        private System.Windows.Forms.Label lblExpectedCash;
        private etlc_rms.Controls.RmsButton btnShiftAction;
        private System.Windows.Forms.SplitContainer splitPos;
        private etlc_rms.Controls.CardPanel pnlLeftCard;
        private System.Windows.Forms.Panel pnlProdSearchBar;
        private etlc_rms.Controls.SearchBox searchProducts;
        private etlc_rms.Controls.RmsButton btnAddSelected;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdStock;
        private etlc_rms.Controls.CardPanel pnlRightCard;
        private System.Windows.Forms.Panel pnlCustomerBar;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartTotal;
        private System.Windows.Forms.DataGridViewButtonColumn colCartMinus;
        private System.Windows.Forms.DataGridViewButtonColumn colCartPlus;
        private System.Windows.Forms.DataGridViewButtonColumn colCartRemove;
        private System.Windows.Forms.Panel pnlCartFooter;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalValue;
        private etlc_rms.Controls.RmsButton btnHold;
        private etlc_rms.Controls.RmsButton btnPay;
        private etlc_rms.Controls.LoadingOverlay loadingOverlay;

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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle qtyBtnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle removeBtnStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlShiftBar = new System.Windows.Forms.Panel();
            this.btnShiftAction = new etlc_rms.Controls.RmsButton();
            this.lblExpectedCash = new System.Windows.Forms.Label();
            this.badgeShift = new etlc_rms.Controls.StatusBadge();
            this.splitPos = new System.Windows.Forms.SplitContainer();
            this.pnlLeftCard = new etlc_rms.Controls.CardPanel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.colProdCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlProdSearchBar = new System.Windows.Forms.Panel();
            this.btnAddSelected = new etlc_rms.Controls.RmsButton();
            this.searchProducts = new etlc_rms.Controls.SearchBox();
            this.pnlRightCard = new etlc_rms.Controls.CardPanel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colCartItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartMinus = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCartPlus = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCartRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlCartFooter = new System.Windows.Forms.Panel();
            this.btnPay = new etlc_rms.Controls.RmsButton();
            this.btnHold = new etlc_rms.Controls.RmsButton();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.pnlCustomerBar = new System.Windows.Forms.Panel();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.pnlShiftBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPos)).BeginInit();
            this.splitPos.Panel1.SuspendLayout();
            this.splitPos.Panel2.SuspendLayout();
            this.splitPos.SuspendLayout();
            this.pnlLeftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProdSearchBar.SuspendLayout();
            this.pnlRightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartFooter.SuspendLayout();
            this.pnlCustomerBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // Styles
            // 
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(228)))), ((int)(((byte)(230)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            qtyBtnStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            qtyBtnStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            qtyBtnStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            qtyBtnStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            qtyBtnStyle.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            removeBtnStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            removeBtnStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(234)))), ((int)(((byte)(232)))));
            removeBtnStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            removeBtnStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            removeBtnStyle.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            // 
            // pnlShiftBar
            // 
            this.pnlShiftBar.Controls.Add(this.btnShiftAction);
            this.pnlShiftBar.Controls.Add(this.lblExpectedCash);
            this.pnlShiftBar.Controls.Add(this.badgeShift);
            this.pnlShiftBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlShiftBar.Location = new System.Drawing.Point(24, 16);
            this.pnlShiftBar.Name = "pnlShiftBar";
            this.pnlShiftBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlShiftBar.Size = new System.Drawing.Size(952, 50);
            this.pnlShiftBar.TabIndex = 0;
            // 
            // badgeShift
            // 
            this.badgeShift.Location = new System.Drawing.Point(0, 6);
            this.badgeShift.Name = "badgeShift";
            this.badgeShift.Size = new System.Drawing.Size(150, 26);
            this.badgeShift.TabIndex = 0;
            this.badgeShift.Text = "No Open Shift";
            this.badgeShift.Tone = etlc_rms.Controls.StatusBadgeTone.Warning;
            // 
            // lblExpectedCash
            // 
            this.lblExpectedCash.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpectedCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblExpectedCash.Location = new System.Drawing.Point(164, 8);
            this.lblExpectedCash.Name = "lblExpectedCash";
            this.lblExpectedCash.Size = new System.Drawing.Size(420, 24);
            this.lblExpectedCash.TabIndex = 1;
            this.lblExpectedCash.Text = "Open a shift before selling.";
            // 
            // btnShiftAction
            // 
            this.btnShiftAction.CornerRadius = 6;
            this.btnShiftAction.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnShiftAction.Location = new System.Drawing.Point(828, 0);
            this.btnShiftAction.Name = "btnShiftAction";
            this.btnShiftAction.Size = new System.Drawing.Size(124, 38);
            this.btnShiftAction.TabIndex = 2;
            this.btnShiftAction.Text = "Open Shift";
            this.btnShiftAction.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnShiftAction.Click += new System.EventHandler(this.btnShiftAction_Click);
            // 
            // splitPos
            // 
            this.splitPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPos.Location = new System.Drawing.Point(24, 66);
            this.splitPos.Name = "splitPos";
            this.splitPos.Panel1.Controls.Add(this.pnlLeftCard);
            this.splitPos.Panel2.Controls.Add(this.pnlRightCard);
            this.splitPos.Size = new System.Drawing.Size(952, 570);
            this.splitPos.SplitterDistance = 500;
            this.splitPos.SplitterWidth = 12;
            this.splitPos.TabIndex = 1;
            // 
            // pnlLeftCard
            // 
            this.pnlLeftCard.BackColor = System.Drawing.Color.White;
            this.pnlLeftCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlLeftCard.BorderThickness = 1;
            this.pnlLeftCard.CardColor = System.Drawing.Color.White;
            this.pnlLeftCard.Controls.Add(this.dgvProducts);
            this.pnlLeftCard.Controls.Add(this.pnlProdSearchBar);
            this.pnlLeftCard.CornerRadius = 8;
            this.pnlLeftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftCard.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftCard.Name = "pnlLeftCard";
            this.pnlLeftCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlLeftCard.Size = new System.Drawing.Size(560, 570);
            this.pnlLeftCard.TabIndex = 0;
            // 
            // pnlProdSearchBar
            // 
            this.pnlProdSearchBar.Controls.Add(this.btnAddSelected);
            this.pnlProdSearchBar.Controls.Add(this.searchProducts);
            this.pnlProdSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProdSearchBar.Location = new System.Drawing.Point(16, 16);
            this.pnlProdSearchBar.Name = "pnlProdSearchBar";
            this.pnlProdSearchBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlProdSearchBar.Size = new System.Drawing.Size(528, 52);
            this.pnlProdSearchBar.TabIndex = 0;
            // 
            // searchProducts
            // 
            this.searchProducts.BackColor = System.Drawing.Color.Transparent;
            this.searchProducts.DebounceMs = 300;
            this.searchProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchProducts.Location = new System.Drawing.Point(0, 0);
            this.searchProducts.Name = "searchProducts";
            this.searchProducts.PlaceholderText = "Scan barcode or search product (F2)...";
            this.searchProducts.Size = new System.Drawing.Size(416, 40);
            this.searchProducts.TabIndex = 0;
            this.searchProducts.SearchChanged += new System.EventHandler<string>(this.searchProducts_SearchChanged);
            // 
            // btnAddSelected
            // 
            this.btnAddSelected.CornerRadius = 6;
            this.btnAddSelected.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAddSelected.Location = new System.Drawing.Point(416, 0);
            this.btnAddSelected.Name = "btnAddSelected";
            this.btnAddSelected.Size = new System.Drawing.Size(112, 40);
            this.btnAddSelected.TabIndex = 1;
            this.btnAddSelected.Text = "+ Add to Cart";
            this.btnAddSelected.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnAddSelected.Click += new System.EventHandler(this.btnAddSelected_Click);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvProducts.ColumnHeadersHeight = 40;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProdCode,
            this.colProdName,
            this.colProdPrice,
            this.colProdStock});
            this.dgvProducts.DefaultCellStyle = rowStyle;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvProducts.Location = new System.Drawing.Point(16, 68);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowTemplate.Height = 40;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(528, 486);
            this.dgvProducts.TabIndex = 1;
            this.dgvProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellDoubleClick);
            // 
            // colProdCode
            // 
            this.colProdCode.FillWeight = 18F;
            this.colProdCode.HeaderText = "Code";
            this.colProdCode.Name = "colProdCode";
            // 
            // colProdName
            // 
            this.colProdName.FillWeight = 46F;
            this.colProdName.HeaderText = "Product";
            this.colProdName.Name = "colProdName";
            // 
            // colProdPrice
            // 
            this.colProdPrice.DefaultCellStyle = numStyle;
            this.colProdPrice.FillWeight = 18F;
            this.colProdPrice.HeaderText = "Price";
            this.colProdPrice.Name = "colProdPrice";
            // 
            // colProdStock
            // 
            this.colProdStock.DefaultCellStyle = numStyle;
            this.colProdStock.FillWeight = 18F;
            this.colProdStock.HeaderText = "Stock";
            this.colProdStock.Name = "colProdStock";
            // 
            // pnlRightCard
            // 
            this.pnlRightCard.BackColor = System.Drawing.Color.White;
            this.pnlRightCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.pnlRightCard.BorderThickness = 1;
            this.pnlRightCard.CardColor = System.Drawing.Color.White;
            this.pnlRightCard.Controls.Add(this.dgvCart);
            this.pnlRightCard.Controls.Add(this.pnlCartFooter);
            this.pnlRightCard.Controls.Add(this.pnlCustomerBar);
            this.pnlRightCard.CornerRadius = 8;
            this.pnlRightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightCard.Location = new System.Drawing.Point(0, 0);
            this.pnlRightCard.Name = "pnlRightCard";
            this.pnlRightCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlRightCard.Size = new System.Drawing.Size(380, 570);
            this.pnlRightCard.TabIndex = 0;
            // 
            // pnlCustomerBar
            // 
            this.pnlCustomerBar.Controls.Add(this.cmbCustomer);
            this.pnlCustomerBar.Controls.Add(this.lblCustomer);
            this.pnlCustomerBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomerBar.Location = new System.Drawing.Point(16, 16);
            this.pnlCustomerBar.Name = "pnlCustomerBar";
            this.pnlCustomerBar.Size = new System.Drawing.Size(348, 56);
            this.pnlCustomerBar.TabIndex = 0;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblCustomer.Location = new System.Drawing.Point(0, 0);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(348, 20);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "Customer (F4)";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Location = new System.Drawing.Point(0, 20);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(348, 25);
            this.cmbCustomer.TabIndex = 1;
            // 
            // dgvCart
            // 
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCart.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvCart.ColumnHeadersHeight = 40;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCartItem,
            this.colCartQty,
            this.colCartPrice,
            this.colCartTotal,
            this.colCartMinus,
            this.colCartPlus,
            this.colCartRemove});
            this.dgvCart.DefaultCellStyle = rowStyle;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvCart.Location = new System.Drawing.Point(16, 72);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowTemplate.Height = 40;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(408, 348);
            this.dgvCart.TabIndex = 1;
            this.dgvCart.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCart_CellContentClick);
            // 
            // colCartItem
            // 
            this.colCartItem.FillWeight = 38F;
            this.colCartItem.HeaderText = "Item";
            this.colCartItem.Name = "colCartItem";
            // 
            // colCartQty
            // 
            this.colCartQty.DefaultCellStyle = numStyle;
            this.colCartQty.FillWeight = 12F;
            this.colCartQty.HeaderText = "Qty";
            this.colCartQty.Name = "colCartQty";
            // 
            // colCartPrice
            // 
            this.colCartPrice.DefaultCellStyle = numStyle;
            this.colCartPrice.FillWeight = 22F;
            this.colCartPrice.HeaderText = "Price";
            this.colCartPrice.Name = "colCartPrice";
            // 
            // colCartTotal
            // 
            this.colCartTotal.DefaultCellStyle = numStyle;
            this.colCartTotal.FillWeight = 28F;
            this.colCartTotal.HeaderText = "Total";
            this.colCartTotal.Name = "colCartTotal";
            // 
            // colCartMinus
            // 
            this.colCartMinus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCartMinus.DefaultCellStyle = qtyBtnStyle;
            this.colCartMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colCartMinus.HeaderText = "";
            this.colCartMinus.Name = "colCartMinus";
            this.colCartMinus.Text = "-";
            this.colCartMinus.UseColumnTextForButtonValue = true;
            this.colCartMinus.Width = 32;
            // 
            // colCartPlus
            // 
            this.colCartPlus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCartPlus.DefaultCellStyle = qtyBtnStyle;
            this.colCartPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colCartPlus.HeaderText = "";
            this.colCartPlus.Name = "colCartPlus";
            this.colCartPlus.Text = "+";
            this.colCartPlus.UseColumnTextForButtonValue = true;
            this.colCartPlus.Width = 32;
            // 
            // colCartRemove
            // 
            this.colCartRemove.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCartRemove.DefaultCellStyle = removeBtnStyle;
            this.colCartRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colCartRemove.HeaderText = "Actions";
            this.colCartRemove.Name = "colCartRemove";
            this.colCartRemove.Text = "Remove";
            this.colCartRemove.UseColumnTextForButtonValue = true;
            this.colCartRemove.Width = 68;
            // 
            // pnlCartFooter
            // 
            this.pnlCartFooter.Controls.Add(this.btnPay);
            this.pnlCartFooter.Controls.Add(this.btnHold);
            this.pnlCartFooter.Controls.Add(this.lblTotalValue);
            this.pnlCartFooter.Controls.Add(this.lblTotal);
            this.pnlCartFooter.Controls.Add(this.lblSubtotalValue);
            this.pnlCartFooter.Controls.Add(this.lblSubtotal);
            this.pnlCartFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartFooter.Location = new System.Drawing.Point(16, 420);
            this.pnlCartFooter.Name = "pnlCartFooter";
            this.pnlCartFooter.Size = new System.Drawing.Size(408, 134);
            this.pnlCartFooter.TabIndex = 2;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.lblSubtotal.Location = new System.Drawing.Point(0, 10);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(140, 22);
            this.lblSubtotal.TabIndex = 1;
            this.lblSubtotal.Text = "Subtotal:";
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotalValue.Location = new System.Drawing.Point(248, 10);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(160, 22);
            this.lblSubtotalValue.TabIndex = 2;
            this.lblSubtotalValue.Text = "₱0.00";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            this.lblTotal.Location = new System.Drawing.Point(0, 38);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(120, 34);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "Total:";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(30)))), ((int)(((byte)(43)))));
            this.lblTotalValue.Location = new System.Drawing.Point(208, 34);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(200, 38);
            this.lblTotalValue.TabIndex = 4;
            this.lblTotalValue.Text = "₱0.00";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnHold
            // 
            this.btnHold.CornerRadius = 8;
            this.btnHold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHold.Enabled = false;
            this.btnHold.FlatAppearance.BorderSize = 0;
            this.btnHold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHold.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHold.Location = new System.Drawing.Point(0, 82);
            this.btnHold.Name = "btnHold";
            this.btnHold.Size = new System.Drawing.Size(112, 44);
            this.btnHold.TabIndex = 5;
            this.btnHold.Text = "Hold";
            this.btnHold.UseVisualStyleBackColor = false;
            this.btnHold.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnHold.Click += new System.EventHandler(this.btnHold_Click);
            // 
            // btnPay
            // 
            this.btnPay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPay.CornerRadius = 8;
            this.btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPay.Enabled = false;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.Location = new System.Drawing.Point(122, 82);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(286, 44);
            this.btnPay.TabIndex = 6;
            this.btnPay.Text = "Pay";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // loadingOverlay
            // 
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(24, 16);
            this.loadingOverlay.Message = "Loading...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(952, 620);
            this.loadingOverlay.TabIndex = 2;
            this.loadingOverlay.Visible = false;
            // 
            // PosView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.splitPos);
            this.Controls.Add(this.pnlShiftBar);
            this.Name = "PosView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.pnlShiftBar.ResumeLayout(false);
            this.splitPos.Panel1.ResumeLayout(false);
            this.splitPos.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPos)).EndInit();
            this.splitPos.ResumeLayout(false);
            this.pnlLeftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProdSearchBar.ResumeLayout(false);
            this.pnlRightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartFooter.ResumeLayout(false);
            this.pnlCustomerBar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
