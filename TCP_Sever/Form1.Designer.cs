namespace TCP_Sever;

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
        lblIP = new Label();
        txtIP = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        txtStatus = new TextBox();
        lblLog = new Label();
        txtLog = new TextBox();
        lblClients = new Label();
        listBoxClients = new ListBox();
        btnClearLog = new Button();
        chkShowRawData = new CheckBox();
        lblRegAddress = new Label();
        txtRegAddress = new TextBox();
        lblRegValue = new Label();
        txtRegValue = new TextBox();
        cmbDataType = new ComboBox();
        btnSetRegister = new Button();
        lblCoilAddress = new Label();
        txtCoilAddress = new TextBox();
        chkCoilState = new CheckBox();
        btnSetCoil = new Button();
        SuspendLayout();
        // 
        // lblIP
        // 
        lblIP.AutoSize = true;
        lblIP.Location = new Point(20, 20);
        lblIP.Name = "lblIP";
        lblIP.Size = new Size(66, 24);
        lblIP.TabIndex = 0;
        lblIP.Text = "IP地址:";
        // 
        // txtIP
        // 
        txtIP.Location = new Point(94, 17);
        txtIP.Name = "txtIP";
        txtIP.Size = new Size(150, 30);
        txtIP.TabIndex = 1;
        txtIP.Text = "127.0.0.1";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Location = new Point(260, 20);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(68, 24);
        lblPort.TabIndex = 2;
        lblPort.Text = "端口号:";
        // 
        // txtPort
        // 
        txtPort.Location = new Point(334, 17);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(100, 30);
        txtPort.TabIndex = 3;
        txtPort.Text = "502";
        // 
        // btnStart
        // 
        btnStart.Location = new Point(450, 15);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(100, 35);
        btnStart.TabIndex = 4;
        btnStart.Text = "启动服务器";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        // 
        // btnStop
        // 
        btnStop.Enabled = false;
        btnStop.Location = new Point(560, 15);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(100, 35);
        btnStop.TabIndex = 5;
        btnStop.Text = "停止服务器";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(20, 70);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(50, 24);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "状态:";
        // 
        // txtStatus
        // 
        txtStatus.Location = new Point(94, 67);
        txtStatus.Name = "txtStatus";
        txtStatus.ReadOnly = true;
        txtStatus.Size = new Size(336, 30);
        txtStatus.TabIndex = 5;
        txtStatus.Text = "未启动";
        // 
        // lblLog
        // 
        lblLog.AutoSize = true;
        lblLog.Location = new Point(20, 110);
        lblLog.Name = "lblLog";
        lblLog.Size = new Size(50, 24);
        lblLog.TabIndex = 8;
        lblLog.Text = "日志:";
        // 
        // txtLog
        // 
        txtLog.Location = new Point(20, 135);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(760, 276);
        txtLog.TabIndex = 9;
        // 
        // lblClients
        // 
        lblClients.AutoSize = true;
        lblClients.Location = new Point(666, 26);
        lblClients.Name = "lblClients";
        lblClients.Size = new Size(118, 24);
        lblClients.TabIndex = 6;
        lblClients.Text = "已连接客户端";
        // 
        // listBoxClients
        // 
        listBoxClients.FormattingEnabled = true;
        listBoxClients.Location = new Point(450, 50);
        listBoxClients.Name = "listBoxClients";
        listBoxClients.Size = new Size(330, 188);
        listBoxClients.TabIndex = 7;
        // 
        // btnClearLog
        // 
        btnClearLog.Location = new Point(94, 104);
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Size = new Size(100, 30);
        btnClearLog.TabIndex = 10;
        btnClearLog.Text = "清空日志";
        btnClearLog.UseVisualStyleBackColor = true;
        btnClearLog.Click += btnClearLog_Click;
        // 
        // chkShowRawData
        // 
        chkShowRawData.AutoSize = true;
        chkShowRawData.Location = new Point(290, 106);
        chkShowRawData.Name = "chkShowRawData";
        chkShowRawData.Size = new Size(140, 28);
        chkShowRawData.TabIndex = 11;
        chkShowRawData.Text = "显示原始数据";
        chkShowRawData.UseVisualStyleBackColor = true;
        // 
        // lblRegAddress
        // 
        lblRegAddress.AutoSize = true;
        lblRegAddress.Location = new Point(20, 420);
        lblRegAddress.Name = "lblRegAddress";
        lblRegAddress.Size = new Size(104, 24);
        lblRegAddress.TabIndex = 12;
        lblRegAddress.Text = "寄存器地址:";
        // 
        // txtRegAddress
        // 
        txtRegAddress.Location = new Point(130, 417);
        txtRegAddress.Name = "txtRegAddress";
        txtRegAddress.Size = new Size(80, 30);
        txtRegAddress.TabIndex = 13;
        // 
        // lblRegValue
        // 
        lblRegValue.AutoSize = true;
        lblRegValue.Location = new Point(239, 420);
        lblRegValue.Name = "lblRegValue";
        lblRegValue.Size = new Size(50, 24);
        lblRegValue.TabIndex = 14;
        lblRegValue.Text = "值:";
        // 
        // txtRegValue
        // 
        txtRegValue.Location = new Point(330, 417);
        txtRegValue.Name = "txtRegValue";
        txtRegValue.Size = new Size(100, 30);
        txtRegValue.TabIndex = 15;
        // 
        // cmbDataType
        // 
        cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDataType.FormattingEnabled = true;
        cmbDataType.Items.AddRange(new object[] { "Int", "Short", "Float", "Double", "String" });
        cmbDataType.Location = new Point(448, 417);
        cmbDataType.Name = "cmbDataType";
        cmbDataType.Size = new Size(100, 32);
        cmbDataType.TabIndex = 15;
        cmbDataType.SelectedIndex = 0;
        // 
        // btnSetRegister
        // 
        btnSetRegister.Location = new Point(560, 417);
        btnSetRegister.Name = "btnSetRegister";
        btnSetRegister.Size = new Size(116, 30);
        btnSetRegister.TabIndex = 16;
        btnSetRegister.Text = "设置寄存器";
        btnSetRegister.UseVisualStyleBackColor = true;
        btnSetRegister.Click += btnSetRegister_Click;
        // 
        // lblCoilAddress
        // 
        lblCoilAddress.AutoSize = true;
        lblCoilAddress.Location = new Point(20, 465);
        lblCoilAddress.Name = "lblCoilAddress";
        lblCoilAddress.Size = new Size(86, 24);
        lblCoilAddress.TabIndex = 17;
        lblCoilAddress.Text = "线圈地址:";
        // 
        // txtCoilAddress
        // 
        txtCoilAddress.Location = new Point(130, 462);
        txtCoilAddress.Name = "txtCoilAddress";
        txtCoilAddress.Size = new Size(80, 30);
        txtCoilAddress.TabIndex = 18;
        // 
        // chkCoilState
        // 
        chkCoilState.AutoSize = true;
        chkCoilState.Location = new Point(239, 470);
        chkCoilState.Name = "chkCoilState";
        chkCoilState.Size = new Size(62, 28);
        chkCoilState.TabIndex = 19;
        chkCoilState.Text = "ON";
        chkCoilState.UseVisualStyleBackColor = true;
        // 
        // btnSetCoil
        // 
        btnSetCoil.Location = new Point(477, 470);
        btnSetCoil.Name = "btnSetCoil";
        btnSetCoil.Size = new Size(75, 30);
        btnSetCoil.TabIndex = 20;
        btnSetCoil.Text = "设置";
        btnSetCoil.UseVisualStyleBackColor = true;
        btnSetCoil.Click += btnSetCoil_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(10F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 522);
        Controls.Add(btnSetCoil);
        Controls.Add(chkCoilState);
        Controls.Add(txtCoilAddress);
        Controls.Add(lblCoilAddress);
        Controls.Add(btnSetRegister);
         Controls.Add(cmbDataType);
         Controls.Add(txtRegValue);
         Controls.Add(lblRegValue);
        Controls.Add(txtRegAddress);
        Controls.Add(lblRegAddress);
        Controls.Add(chkShowRawData);
        Controls.Add(btnClearLog);
        Controls.Add(txtLog);
        Controls.Add(lblLog);
        Controls.Add(listBoxClients);
        Controls.Add(lblClients);
        Controls.Add(txtStatus);
        Controls.Add(lblStatus);
        Controls.Add(btnStop);
        Controls.Add(btnStart);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        Controls.Add(txtIP);
        Controls.Add(lblIP);
        Font = new Font("Microsoft YaHei UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TCP服务器 (从站)";
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblIP;
    private System.Windows.Forms.TextBox txtIP;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.TextBox txtStatus;
    private System.Windows.Forms.Label lblClients;
    private System.Windows.Forms.ListBox listBoxClients;
    private System.Windows.Forms.Label lblLog;
    private System.Windows.Forms.TextBox txtLog;
    private System.Windows.Forms.Button btnClearLog;
    private System.Windows.Forms.CheckBox chkShowRawData;
    private System.Windows.Forms.Label lblRegAddress;
    private System.Windows.Forms.TextBox txtRegAddress;
    private System.Windows.Forms.Label lblRegValue;
    private System.Windows.Forms.TextBox txtRegValue;
    private System.Windows.Forms.ComboBox cmbDataType;
    private System.Windows.Forms.Button btnSetRegister;
    private System.Windows.Forms.Label lblCoilAddress;
    private System.Windows.Forms.TextBox txtCoilAddress;
    private System.Windows.Forms.CheckBox chkCoilState;
    private System.Windows.Forms.Button btnSetCoil;
}