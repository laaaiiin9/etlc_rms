namespace etlc_rms.Views.Inventory
{
    partial class ProductsView
    {
        private System.ComponentModel.IContainer components = null;
        private etlc_rms.Controls.PageHeader pageHeader;
        private etlc_rms.Controls.CardPanel pnlProductsCard;
        private System.Windows.Forms.Panel pnlProdToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpProdFilters;
        private etlc_rms.Controls.SearchBox searchProducts;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.ComboBox cmbProdStatusFilter;
        private System.Windows.Forms.FlowLayoutPanel flpProdActions;
        private etlc_rms.Controls.RmsButton btnEditProduct;
        private etlc_rms.Controls.RmsButton btnArchiveProduct;
        private etlc_rms.Controls.RmsButton btnRestoreProduct;
        private etlc_rms.Controls.RmsButton btnAddProduct;
        private System.Windows.Forms.Panel pnlProdGridHost;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPCat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPStatus;
        private etlc_rms.Controls.EmptyState emptyProducts;
        private etlc_rms.Controls.PaginationBar paginationProducts;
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
            this.pageHeader = new etlc_rms.Controls.PageHeader();
            this.pnlProductsCard = new etlc_rms.Controls.CardPanel();
            this.pnlProdGridHost = new System.Windows.Forms.Panel();
            this.emptyProducts = new etlc_rms.Controls.EmptyState();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.colPId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paginationProducts = new etlc_rms.Controls.PaginationBar();
            this.pnlProdToolbar = new System.Windows.Forms.Panel();
            this.flpProdFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.searchProducts = new etlc_rms.Controls.SearchBox();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.cmbProdStatusFilter = new System.Windows.Forms.ComboBox();
            this.flpProdActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEditProduct = new etlc_rms.Controls.RmsButton();
            this.btnArchiveProduct = new etlc_rms.Controls.RmsButton();
            this.btnRestoreProduct = new etlc_rms.Controls.RmsButton();
            this.btnAddProduct = new etlc_rms.Controls.RmsButton();
            this.loadingOverlay = new etlc_rms.Controls.LoadingOverlay();
            this.pnlProductsCard.SuspendLayout();
            this.pnlProdGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProdToolbar.SuspendLayout();
            this.flpProdFilters.SuspendLayout();
            this.flpProdActions.SuspendLayout();
            this.SuspendLayout();
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(228)))), ((int)(((byte)(230)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(33)))), ((int)(((byte)(37)))));
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // pageHeader
            this.pageHeader.BackColor = System.Drawing.Color.Transparent;
            this.pageHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader.Location = new System.Drawing.Point(24, 16);
            this.pageHeader.Name = "pageHeader";
            this.pageHeader.Size = new System.Drawing.Size(952, 72);
            this.pageHeader.Subtitle = "Manage your Appliances and Home Furniture product catalog and pricing.";
            this.pageHeader.TabIndex = 0;
            this.pageHeader.Title = "Products";
            // pnlProductsCard
            this.pnlProductsCard.Controls.Add(this.pnlProdGridHost);
            this.pnlProductsCard.Controls.Add(this.paginationProducts);
            this.pnlProductsCard.Controls.Add(this.pnlProdToolbar);
            this.pnlProductsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductsCard.Location = new System.Drawing.Point(24, 88);
            this.pnlProductsCard.Name = "pnlProductsCard";
            this.pnlProductsCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlProductsCard.Size = new System.Drawing.Size(952, 548);
            this.pnlProductsCard.TabIndex = 1;
            // pnlProdToolbar
            this.pnlProdToolbar.Controls.Add(this.flpProdActions);
            this.pnlProdToolbar.Controls.Add(this.flpProdFilters);
            this.pnlProdToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProdToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlProdToolbar.Name = "pnlProdToolbar";
            this.pnlProdToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlProdToolbar.Size = new System.Drawing.Size(920, 52);
            this.pnlProdToolbar.TabIndex = 0;
            // flpProdFilters
            this.flpProdFilters.AutoSize = true;
            this.flpProdFilters.Controls.Add(this.searchProducts);
            this.flpProdFilters.Controls.Add(this.cmbFilterCategory);
            this.flpProdFilters.Controls.Add(this.cmbProdStatusFilter);
            this.flpProdFilters.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpProdFilters.Location = new System.Drawing.Point(0, 0);
            this.flpProdFilters.Name = "flpProdFilters";
            this.flpProdFilters.Size = new System.Drawing.Size(510, 40);
            this.flpProdFilters.TabIndex = 0;
            this.flpProdFilters.WrapContents = false;
            this.searchProducts.Location = new System.Drawing.Point(0, 0);
            this.searchProducts.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.searchProducts.Name = "searchProducts";
            this.searchProducts.PlaceholderText = "Search ID or product name...";
            this.searchProducts.Size = new System.Drawing.Size(230, 38);
            this.searchProducts.TabIndex = 0;
            this.searchProducts.SearchChanged += new System.EventHandler<string>(this.searchProducts_SearchChanged);
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(238, 6);
            this.cmbFilterCategory.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(148, 25);
            this.cmbFilterCategory.TabIndex = 1;
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);
            this.cmbProdStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbProdStatusFilter.FormattingEnabled = true;
            this.cmbProdStatusFilter.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "All Status"});
            this.cmbProdStatusFilter.Location = new System.Drawing.Point(394, 6);
            this.cmbProdStatusFilter.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.cmbProdStatusFilter.Name = "cmbProdStatusFilter";
            this.cmbProdStatusFilter.Size = new System.Drawing.Size(116, 25);
            this.cmbProdStatusFilter.TabIndex = 2;
            this.cmbProdStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbProdStatusFilter_SelectedIndexChanged);
            // flpProdActions
            this.flpProdActions.AutoSize = true;
            this.flpProdActions.Controls.Add(this.btnEditProduct);
            this.flpProdActions.Controls.Add(this.btnArchiveProduct);
            this.flpProdActions.Controls.Add(this.btnRestoreProduct);
            this.flpProdActions.Controls.Add(this.btnAddProduct);
            this.flpProdActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpProdActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpProdActions.Location = new System.Drawing.Point(504, 0);
            this.flpProdActions.Name = "flpProdActions";
            this.flpProdActions.Size = new System.Drawing.Size(416, 40);
            this.flpProdActions.TabIndex = 1;
            this.flpProdActions.WrapContents = false;
            this.btnEditProduct.CornerRadius = 6;
            this.btnEditProduct.Enabled = false;
            this.btnEditProduct.Location = new System.Drawing.Point(0, 0);
            this.btnEditProduct.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(76, 38);
            this.btnEditProduct.TabIndex = 0;
            this.btnEditProduct.Text = "Edit";
            this.btnEditProduct.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            this.btnArchiveProduct.CornerRadius = 6;
            this.btnArchiveProduct.Enabled = false;
            this.btnArchiveProduct.Location = new System.Drawing.Point(84, 0);
            this.btnArchiveProduct.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnArchiveProduct.Name = "btnArchiveProduct";
            this.btnArchiveProduct.Size = new System.Drawing.Size(96, 38);
            this.btnArchiveProduct.TabIndex = 1;
            this.btnArchiveProduct.Text = "Deactivate";
            this.btnArchiveProduct.Variant = etlc_rms.Controls.RmsButtonVariant.Danger;
            this.btnArchiveProduct.Click += new System.EventHandler(this.btnArchiveProduct_Click);
            this.btnRestoreProduct.CornerRadius = 6;
            this.btnRestoreProduct.Enabled = false;
            this.btnRestoreProduct.Location = new System.Drawing.Point(188, 0);
            this.btnRestoreProduct.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRestoreProduct.Name = "btnRestoreProduct";
            this.btnRestoreProduct.Size = new System.Drawing.Size(84, 38);
            this.btnRestoreProduct.TabIndex = 2;
            this.btnRestoreProduct.Text = "Restore";
            this.btnRestoreProduct.Variant = etlc_rms.Controls.RmsButtonVariant.Secondary;
            this.btnRestoreProduct.Click += new System.EventHandler(this.btnRestoreProduct_Click);
            this.btnAddProduct.CornerRadius = 6;
            this.btnAddProduct.Location = new System.Drawing.Point(280, 0);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(132, 38);
            this.btnAddProduct.TabIndex = 3;
            this.btnAddProduct.Text = "+ Add Product";
            this.btnAddProduct.Variant = etlc_rms.Controls.RmsButtonVariant.Primary;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // pnlProdGridHost
            this.pnlProdGridHost.Controls.Add(this.emptyProducts);
            this.pnlProdGridHost.Controls.Add(this.dgvProducts);
            this.pnlProdGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProdGridHost.Location = new System.Drawing.Point(16, 68);
            this.pnlProdGridHost.Name = "pnlProdGridHost";
            this.pnlProdGridHost.Size = new System.Drawing.Size(920, 420);
            this.pnlProdGridHost.TabIndex = 1;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvProducts.ColumnHeadersHeight = 40;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPId, this.colPName, this.colPCat, this.colPPrice, this.colPCost, this.colPQty, this.colPStock, this.colPStatus});
            this.dgvProducts.DefaultCellStyle = rowStyle;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(223)))));
            this.dgvProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowTemplate.Height = 40;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(920, 420);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellDoubleClick);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            this.colPId.FillWeight = 8F; this.colPId.HeaderText = "ID"; this.colPId.Name = "colPId";
            this.colPName.FillWeight = 28F; this.colPName.HeaderText = "Product Name"; this.colPName.Name = "colPName";
            this.colPCat.FillWeight = 16F; this.colPCat.HeaderText = "Section"; this.colPCat.Name = "colPCat";
            this.colPPrice.DefaultCellStyle = numStyle; this.colPPrice.FillWeight = 11F; this.colPPrice.HeaderText = "Price"; this.colPPrice.Name = "colPPrice";
            this.colPCost.DefaultCellStyle = numStyle; this.colPCost.FillWeight = 11F; this.colPCost.HeaderText = "Avg Cost"; this.colPCost.Name = "colPCost";
            this.colPQty.DefaultCellStyle = numStyle; this.colPQty.FillWeight = 9F; this.colPQty.HeaderText = "On Hand"; this.colPQty.Name = "colPQty";
            this.colPStock.FillWeight = 9F; this.colPStock.HeaderText = "Stock"; this.colPStock.Name = "colPStock";
            this.colPStatus.FillWeight = 8F; this.colPStatus.HeaderText = "Status"; this.colPStatus.Name = "colPStatus";
            this.emptyProducts.ActionText = "Add Product";
            this.emptyProducts.BackColor = System.Drawing.Color.White;
            this.emptyProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyProducts.IconGlyph = "\uE719";
            this.emptyProducts.Location = new System.Drawing.Point(0, 0);
            this.emptyProducts.Message = "Add Appliances or Home Furniture products to your catalog.";
            this.emptyProducts.Name = "emptyProducts";
            this.emptyProducts.Size = new System.Drawing.Size(920, 420);
            this.emptyProducts.TabIndex = 1;
            this.emptyProducts.Title = "No products found";
            this.emptyProducts.Visible = false;
            this.emptyProducts.ActionClicked += new System.EventHandler(this.btnAddProduct_Click);
            this.paginationProducts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paginationProducts.Location = new System.Drawing.Point(16, 488);
            this.paginationProducts.Name = "paginationProducts";
            this.paginationProducts.Size = new System.Drawing.Size(920, 44);
            this.paginationProducts.TabIndex = 2;
            this.paginationProducts.PageChanged += new System.EventHandler<etlc_rms.Controls.PageChangedEventArgs>(this.paginationProducts_PageChanged);
            // loadingOverlay
            this.loadingOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.loadingOverlay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loadingOverlay.Location = new System.Drawing.Point(24, 16);
            this.loadingOverlay.Message = "Loading products...";
            this.loadingOverlay.Name = "loadingOverlay";
            this.loadingOverlay.Size = new System.Drawing.Size(952, 620);
            this.loadingOverlay.TabIndex = 2;
            this.loadingOverlay.Visible = false;
            // ProductsView
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.loadingOverlay);
            this.Controls.Add(this.pnlProductsCard);
            this.Controls.Add(this.pageHeader);
            this.Name = "ProductsView";
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
            this.Size = new System.Drawing.Size(1000, 660);
            this.pnlProductsCard.ResumeLayout(false);
            this.pnlProdGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProdToolbar.ResumeLayout(false);
            this.pnlProdToolbar.PerformLayout();
            this.flpProdFilters.ResumeLayout(false);
            this.flpProdFilters.PerformLayout();
            this.flpProdActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
