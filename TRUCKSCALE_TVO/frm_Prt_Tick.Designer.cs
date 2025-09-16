
namespace TRUCKSCALE_TVO
{
    partial class frm_Prt_Tick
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Prt_Tick));
            this.TSC_Finsh_WGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DataSet1 = new TRUCKSCALE_TVO.DataSet1();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.TSC_Finsh_WGTableAdapter = new TRUCKSCALE_TVO.DataSet1TableAdapters.TSC_Finsh_WGTableAdapter();
            this.DATASET_FINISH = new TRUCKSCALE_TVO.DATASET_FINISH();
            ((System.ComponentModel.ISupportInitialize)(this.TSC_Finsh_WGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DATASET_FINISH)).BeginInit();
            this.SuspendLayout();
            // 
            // TSC_Finsh_WGBindingSource
            // 
            this.TSC_Finsh_WGBindingSource.DataMember = "TSC_Finsh_WG";
            this.TSC_Finsh_WGBindingSource.DataSource = this.DataSet1;
            // 
            // DataSet1
            // 
            this.DataSet1.DataSetName = "DataSet1";
            this.DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DATASET_Finish";
            reportDataSource1.Value = this.TSC_Finsh_WGBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "TRUCKSCALE_TVO.Tick - Use.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(800, 450);
            this.reportViewer1.TabIndex = 0;
            // 
            // TSC_Finsh_WGTableAdapter
            // 
            this.TSC_Finsh_WGTableAdapter.ClearBeforeFill = true;
            // 
            // DATASET_FINISH
            // 
            this.DATASET_FINISH.DataSetName = "DATASET_FINISH";
            this.DATASET_FINISH.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // frm_Prt_Tick
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.reportViewer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_Prt_Tick";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ตัวอย่างหน้าแบบตั๋ว";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Prt_Tick_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TSC_Finsh_WGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DATASET_FINISH)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource TSC_Finsh_WGBindingSource;
        private DataSet1 DataSet1;
        private DataSet1TableAdapters.TSC_Finsh_WGTableAdapter TSC_Finsh_WGTableAdapter;
        public Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private DATASET_FINISH DATASET_FINISH;
    }
}