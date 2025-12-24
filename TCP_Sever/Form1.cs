using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TCP_Sever;

public partial class Form1 : Form
{
    private TcpListener? tcpListener;
    private bool isRunning = false;
    private List<TcpClient> connectedClients = new List<TcpClient>();
    private CancellationTokenSource? cancellationTokenSource;
    
    // 存储寄存器数据：地址 -> (数据类型, 字节数组)
    // Int: 2个寄存器，Short: 1个寄存器，Float: 2个寄存器，Double: 4个寄存器，String: 可变长度
    private Dictionary<ushort, (string dataType, byte[] data)> registerValues = new Dictionary<ushort, (string, byte[])>();
    
    // 存储线圈状态：地址 -> 状态（bool）
    private Dictionary<ushort, bool> coilStates = new Dictionary<ushort, bool>();

    public Form1()
    {
        InitializeComponent();
        InitializeIPAddress();
        UpdateUI();
    }

    private void InitializeIPAddress()
    {
        // 设置默认IP地址为127.0.0.1（监听所有接口）
        txtIP.Text = "127.0.0.1";
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        // 验证IP地址
        if (!IPAddress.TryParse(txtIP.Text, out IPAddress? ipAddress))
        {
            MessageBox.Show("请输入有效的IP地址", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 检查IP地址是否可用（0.0.0.0 和 127.0.0.1 总是可用的，其他需要验证是否在本机网络接口上）
        if (ipAddress.ToString() != "0.0.0.0" && ipAddress.ToString() != "127.0.0.1")
        {
            if (!IsIPAddressAvailable(ipAddress))
            {
                var localIPs = GetLocalIPAddresses();
                string message = $"IP地址 {ipAddress} 不在本机网络接口上。\n\n可用IP地址：\n";
                foreach (var ip in localIPs)
                {
                    message += $"  - {ip}\n";
                }
                message += "\n或者使用 0.0.0.0 监听所有接口";
                MessageBox.Show(message, "IP地址无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        // 验证端口号
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("请输入有效的端口号 (1-65535)", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            StartServer(ipAddress, port);
        }
        catch (Exception ex)
        {
            string errorMsg = ex.Message;
            if (ex.Message.Contains("在其上下文中") || ex.Message.Contains("无效"))
            {
                errorMsg = $"IP地址 {ipAddress} 无效或不可用。请使用 0.0.0.0 或本机实际拥有的IP地址。\n\n详细错误: {ex.Message}";
                var localIPs = GetLocalIPAddresses();
                if (localIPs.Count > 0)
                {
                    errorMsg += "\n\n本机可用IP地址：";
                    foreach (var ip in localIPs)
                    {
                        errorMsg += $"\n  - {ip}";
                    }
                }
            }
            MessageBox.Show($"启动服务器失败: {errorMsg}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            AddLog($"错误: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查IP地址是否在本机网络接口上
    /// </summary>
    private bool IsIPAddressAvailable(IPAddress ipAddress)
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            return host.AddressList.Any(ip => 
                ip.AddressFamily == AddressFamily.InterNetwork && 
                ip.Equals(ipAddress));
        }
        catch
        {
            // 如果获取失败，允许尝试绑定，让系统抛出错误
            return false;
        }
    }

    /// <summary>
    /// 获取本机可用的IP地址列表
    /// </summary>
    private List<string> GetLocalIPAddresses()
    {
        var ipList = new List<string> { "0.0.0.0", "127.0.0.1" };
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            var localIPs = host.AddressList
                .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                .Select(ip => ip.ToString())
                .ToList();
            ipList.AddRange(localIPs);
        }
        catch
        {
            // 忽略错误
        }
        return ipList.Distinct().ToList();
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        StopServer();
    }

    private void btnClearLog_Click(object sender, EventArgs e)
    {
        txtLog.Clear();
    }

    private void btnSetRegister_Click(object sender, EventArgs e)
    {
        if (!ushort.TryParse(txtRegAddress.Text, out ushort address))
        {
            MessageBox.Show("请输入有效的寄存器地址 (0-65535)", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        string dataType = cmbDataType.Text;
        string valueStr = txtRegValue.Text;
        byte[] dataBytes;
        

        try
        {
            // 根据数据类型转换并存储
            switch (dataType)
            {
                case "Int":
                    if (!int.TryParse(valueStr, out int intValue))
                    {
                        MessageBox.Show("请输入有效的Int值 (-2147483648 到 2147483647)", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    // Int类型也使用CDAB格式（和Float一样）
                    dataBytes = BitConverter.GetBytes(intValue);
                    // CDAB格式：小端字交换（Little-Endian Byte-Swap）
                    // 原始（Windows小端序）：D[0] C[1] B[2] A[3]
                    // 目标：C[0] D[1] A[2] B[3]（索引1,0,3,2）
                    if (BitConverter.IsLittleEndian)
                    {
                        byte[] tempBytes = new byte[4];
                        tempBytes[0] = dataBytes[1];  // C
                        tempBytes[1] = dataBytes[0];  // D
                        tempBytes[2] = dataBytes[3];  // A
                        tempBytes[3] = dataBytes[2];  // B
                        dataBytes = tempBytes;
                    }
                    break;

                case "Short":
                    if (!short.TryParse(valueStr, out short shortValue))
                    {
                        MessageBox.Show("请输入有效的Short值 (-32768 到 32767)", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ushort ushortValue = (ushort)shortValue;  // Modbus寄存器是无符号16位
                    dataBytes = new byte[2];
                    dataBytes[0] = (byte)(ushortValue >> 8);   // 高字节（大端序）
                    dataBytes[1] = (byte)(ushortValue & 0xFF); // 低字节
                    break;

                case "Float":
                    if (!float.TryParse(valueStr, out float floatValue))
                    {
                        MessageBox.Show("请输入有效的Float值", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    dataBytes = BitConverter.GetBytes(floatValue);
                    // CDAB格式：小端字交换（Little-Endian Byte-Swap）
                    // 原始（Windows小端序）：D[0] C[1] B[2] A[3]
                    // 步骤1：交换每个寄存器内的字节 -> C[0] D[1] A[2] B[3]
                    // 步骤2：交换寄存器顺序 -> A[0] B[1] C[2] D[3]
                    // 但CDAB格式要求结果是：C[0] D[1] A[2] B[3]
                    // 所以正确的转换是：先字交换，再字节交换
                    if (BitConverter.IsLittleEndian)
                    {
                        // 方法：直接重新排列字节
                        // 原始：D C B A（索引0,1,2,3）
                        // 目标：C D A B（索引1,0,3,2）
                        byte[] tempBytes = new byte[4];
                        tempBytes[0] = dataBytes[1];  // C
                        tempBytes[1] = dataBytes[0];  // D
                        tempBytes[2] = dataBytes[3];  // A
                        tempBytes[3] = dataBytes[2];  // B
                        dataBytes = tempBytes;
                    }
                    break;

                case "Double":
                    if (!double.TryParse(valueStr, out double doubleValue))
                    {
                        MessageBox.Show("请输入有效的Double值", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    dataBytes = BitConverter.GetBytes(doubleValue);
                    // CDAB格式的双精度（64位，4个寄存器）
                    // 原始（Windows小端序）：H[0] G[1] F[2] E[3] D[4] C[5] B[6] A[7]
                    // Double的CDAB格式：直接按照Float的模式 [1,0,3,2] 应用到整个8字节
                    // 也就是索引 [1,0,3,2,5,4,7,6] - 每2字节交换，然后每4字节交换
                    if (BitConverter.IsLittleEndian)
                    {
                        // 直接按照Float的CDAB模式扩展到8字节
                        byte[] tempBytes = new byte[8];
                        tempBytes[0] = dataBytes[1];  // G -> 索引1
                        tempBytes[1] = dataBytes[0];  // H -> 索引0
                        tempBytes[2] = dataBytes[3];  // E -> 索引3
                        tempBytes[3] = dataBytes[2];  // F -> 索引2
                        tempBytes[4] = dataBytes[5];  // C -> 索引5
                        tempBytes[5] = dataBytes[4];  // D -> 索引4
                        tempBytes[6] = dataBytes[7];  // A -> 索引7
                        tempBytes[7] = dataBytes[6];  // B -> 索引6
                        dataBytes = tempBytes;
                    }
                    break;

                case "String":
                    // String类型使用UTF-8编码
                    dataBytes = Encoding.UTF8.GetBytes(valueStr);
                    // 添加字符串结束符 \0
                    Array.Resize(ref dataBytes, dataBytes.Length + 1);
                    dataBytes[dataBytes.Length - 1] = 0;  // 字符串结束符
                    // 确保是偶数长度（Modbus寄存器是2字节对齐）
                    if (dataBytes.Length % 2 != 0)
                    {
                        Array.Resize(ref dataBytes, dataBytes.Length + 1);
                        dataBytes[dataBytes.Length - 1] = 0;  // 填充对齐字节
                    }
                    break;

                default:
                    MessageBox.Show("请选择有效的数据类型", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            registerValues[address] = (dataType, dataBytes);
            AddLog($"设置寄存器地址 {address} ({dataType}) 的值为: {valueStr}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"设置寄存器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSetCoil_Click(object sender, EventArgs e)
    {
        if (!ushort.TryParse(txtCoilAddress.Text, out ushort address))
        {
            MessageBox.Show("请输入有效的线圈地址 (0-65535)", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        coilStates[address] = chkCoilState.Checked;
        AddLog($"设置线圈地址 {address} 的状态为: {(chkCoilState.Checked ? "ON" : "OFF")}");
    }

    private void StartServer(IPAddress ipAddress, int port)
    {
        try
        {
            tcpListener = new TcpListener(ipAddress, port);
            tcpListener.Start();
            isRunning = true;
            cancellationTokenSource = new CancellationTokenSource();

            UpdateUI();
            string ipDisplay = ipAddress.ToString() == "0.0.0.0" ? "所有接口" : ipAddress.ToString();
            txtStatus.Text = $"运行中 - IP: {ipDisplay}, 端口: {port}";
            AddLog($"服务器已启动，监听地址: {ipDisplay}:{port}");

            // 开始接受客户端连接
            _ = Task.Run(() => AcceptClientsAsync(cancellationTokenSource.Token), cancellationTokenSource.Token);
        }
        catch
        {
            isRunning = false;
            UpdateUI();
            throw;
        }
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && isRunning)
        {
            try
            {
                if (tcpListener != null)
                {
                    var tcpClient = await tcpListener.AcceptTcpClientAsync();
                    
                    // 在UI线程上更新客户端列表
                    this.Invoke((MethodInvoker)delegate
                    {
                        connectedClients.Add(tcpClient);
                        UpdateClientList();
                    });

                    var clientEndPoint = tcpClient.Client.RemoteEndPoint;
                    AddLog($"客户端已连接: {clientEndPoint}");

                    // 为每个客户端启动独立的接收任务
                    _ = Task.Run(() => HandleClientAsync(tcpClient, cancellationToken), cancellationToken);
                }
            }
            catch (ObjectDisposedException)
            {
                // 监听器已被关闭
                break;
            }
            catch (Exception ex)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    AddLog($"接受客户端连接时出错: {ex.Message}");
                }
            }
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        var clientEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "未知";
        NetworkStream? stream = null;

        try
        {
            stream = client.GetStream();
            stream.ReadTimeout = 1000; // 设置读取超时，便于响应取消请求
            byte[] buffer = new byte[4096];

            while (!cancellationToken.IsCancellationRequested && client.Connected)
            {
                try
                {
                    // 直接使用 ReadAsync，它会阻塞直到有数据可读或连接关闭
                    // 不要使用 DataAvailable，因为它可能导致消息丢失
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    
                    if (bytesRead == 0)
                    {
                        AddLog($"客户端 {clientEndPoint} 断开连接（收到0字节）");
                        break; // 客户端断开连接
                    }

                    // 创建请求数据的副本
                    byte[] requestData = new byte[bytesRead];
                    Array.Copy(buffer, 0, requestData, 0, bytesRead);

                    // 检查是否需要显示原始数据（需要在UI线程上访问控件）
                    bool showRawData = false;
                    if (InvokeRequired)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            showRawData = chkShowRawData.Checked;
                        });
                    }
                    else
                    {
                        showRawData = chkShowRawData.Checked;
                    }

                    // 如果勾选了显示原始数据，则显示十六进制格式的原始数据
                    if (showRawData)
                    {
                        string hexData = BitConverter.ToString(buffer, 0, bytesRead);
                        AddLog($"来自 {clientEndPoint} 的原始数据 (长度: {bytesRead} 字节): {hexData}");
                    }

                    // 解析 Modbus TCP 请求并生成响应（二进制格式）
                    byte[]? responseBytes = ParseModbusRequestAndGenerateResponse(requestData);
                    
                    if (responseBytes != null && responseBytes.Length > 0)
                    {
                        // 如果勾选了显示原始数据，则显示响应的十六进制格式
                        if (showRawData)
                        {
                            string responseHex = BitConverter.ToString(responseBytes);
                            AddLog($"向 {clientEndPoint} 发送响应 (长度: {responseBytes.Length} 字节): {responseHex}");
                        }
                        await stream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
                        await stream.FlushAsync(cancellationToken); // 确保数据立即发送
                    }
                    else
                    {
                        AddLog($"无法解析请求或生成响应");
                    }
                }
                catch (OperationCanceledException)
                {
                    // 操作被取消，正常退出
                    break;
                }
                catch (IOException ex)
                {
                    // 连接可能已断开
                    AddLog($"客户端 {clientEndPoint} 连接错误: {ex.Message}");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                AddLog($"处理客户端 {clientEndPoint} 时出错: {ex.Message}");
            }
        }
        finally
        {
            // 客户端断开连接
            this.Invoke((MethodInvoker)delegate
            {
                if (connectedClients.Contains(client))
                {
                    connectedClients.Remove(client);
                    UpdateClientList();
                }
            });

            stream?.Close();
            client.Close();
            AddLog($"客户端已断开: {clientEndPoint}");
        }
    }

    /// <summary>
    /// 解析 Modbus TCP 请求并生成响应
    /// Modbus TCP 请求格式：
    /// [事务ID(2字节)][协议ID(2字节)][长度(2字节)][单元ID(1字节)][功能码(1字节)][数据(N字节)]
    /// Modbus TCP 响应格式：
    /// [事务ID(2字节)][协议ID(2字节)][长度(2字节)][单元ID(1字节)][功能码(1字节)][字节数(1字节)][数据(N字节)]
    /// </summary>
    private byte[]? ParseModbusRequestAndGenerateResponse(byte[] request)
    {
        if (request == null || request.Length < 8)
        {
            AddLog($"错误: 请求数据长度不足 (需要至少8字节，实际: {request?.Length ?? 0} 字节)");
            return null;
        }

        try
        {
            // 解析请求头
            ushort transactionId = (ushort)((request[0] << 8) | request[1]);
            ushort protocolId = (ushort)((request[2] << 8) | request[3]);
            ushort length = (ushort)((request[4] << 8) | request[5]);
            byte unitId = request[6];
            byte functionCode = request[7];

            // 检查协议ID（Modbus TCP固定为0）
            if (protocolId != 0)
            {
                AddLog($"警告: 协议ID不是Modbus协议 (期望0，实际{protocolId})");
            }

            // 根据功能码处理请求
            byte[]? response = null;

            if (functionCode == 0x03) // 读取保持寄存器
            {
                if (request.Length < 12)
                {
                    AddLog($"错误: 读取保持寄存器请求数据不完整");
                    return GenerateModbusErrorResponse(transactionId, unitId, functionCode, 0x02); // 非法数据地址
                }

                ushort startAddress = (ushort)((request[8] << 8) | request[9]);
                ushort quantity = (ushort)((request[10] << 8) | request[11]);

                AddLog($"读取保持寄存器: 起始地址={startAddress}, 数量={quantity}");

                // 构造响应数据
                response = GenerateReadHoldingRegistersResponse(transactionId, unitId, startAddress, quantity);
            }
            else if (functionCode == 0x04) // 读取输入寄存器
            {
                if (request.Length < 12)
                {
                    AddLog($"错误: 读取输入寄存器请求数据不完整");
                    return GenerateModbusErrorResponse(transactionId, unitId, functionCode, 0x02);
                }

                ushort startAddress = (ushort)((request[8] << 8) | request[9]);
                ushort quantity = (ushort)((request[10] << 8) | request[11]);

                AddLog($"读取输入寄存器: 起始地址={startAddress}, 数量={quantity}");

                // 构造响应数据（与保持寄存器相同）
                response = GenerateReadHoldingRegistersResponse(transactionId, unitId, startAddress, quantity);
            }
            else if (functionCode == 0x01) // 读取线圈状态
            {
                if (request.Length < 12)
                {
                    AddLog($"错误: 读取线圈状态请求数据不完整");
                    return GenerateModbusErrorResponse(transactionId, unitId, functionCode, 0x02);
                }

                ushort startAddress = (ushort)((request[8] << 8) | request[9]);
                ushort quantity = (ushort)((request[10] << 8) | request[11]);

                AddLog($"读取线圈状态: 起始地址={startAddress}, 数量={quantity}");

                response = GenerateReadCoilsResponse(transactionId, unitId, startAddress, quantity);
            }
            else if (functionCode == 0x02) // 读取离散输入状态
            {
                if (request.Length < 12)
                {
                    AddLog($"错误: 读取离散输入状态请求数据不完整");
                    return GenerateModbusErrorResponse(transactionId, unitId, functionCode, 0x02);
                }

                ushort startAddress = (ushort)((request[8] << 8) | request[9]);
                ushort quantity = (ushort)((request[10] << 8) | request[11]);

                AddLog($"读取离散输入状态: 起始地址={startAddress}, 数量={quantity}");

                response = GenerateReadCoilsResponse(transactionId, unitId, startAddress, quantity);
            }
            else
            {
                AddLog($"不支持的功能码: {functionCode:X2}");
                return GenerateModbusErrorResponse(transactionId, unitId, functionCode, 0x01); // 非法功能码
            }

            return response;
        }
        catch (Exception ex)
        {
            AddLog($"解析Modbus请求时出错: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 生成读取保持寄存器的响应
    /// </summary>
    private byte[] GenerateReadHoldingRegistersResponse(ushort transactionId, byte unitId, ushort startAddress, ushort quantity)
    {
        // 限制最大数量（每个寄存器2字节）
        if (quantity > 125)
        {
            quantity = 125;
        }

        // 构造响应
        // 响应格式: [事务ID(2)][协议ID(2)][长度(2)][单元ID(1)][功能码(1)][字节数(1)][数据(N)]
        byte byteCount = (byte)(quantity * 2);
        ushort length = (ushort)(3 + byteCount); // 3 = 单元ID(1) + 功能码(1) + 字节数(1)

        byte[] response = new byte[9 + byteCount];
        
        // MBAP头
        response[0] = (byte)(transactionId >> 8);
        response[1] = (byte)(transactionId & 0xFF);
        response[2] = 0x00; // 协议ID高字节
        response[3] = 0x00; // 协议ID低字节
        response[4] = (byte)(length >> 8);
        response[5] = (byte)(length & 0xFF);
        response[6] = unitId;
        response[7] = 0x03; // 功能码
        response[8] = byteCount;

        // 填充寄存器数据（从配置的数据中读取，如果没有配置则返回0）
        for (int i = 0; i < quantity; i++)
        {
            ushort currentAddress = (ushort)(startAddress + i);
            int offset = 9 + i * 2;

            // 查找是否有数据存储在这个地址
            byte byte0 = 0;
            byte byte1 = 0;

            foreach (var kvp in registerValues)
            {
                ushort dataAddress = kvp.Key;
                var (dataType, dataBytes) = kvp.Value;
                int registerCount = GetRegisterCount(dataType, dataBytes.Length);

                // 检查当前地址是否在这个数据范围内
                if (currentAddress >= dataAddress && currentAddress < dataAddress + registerCount)
                {
                    int registerOffset = currentAddress - dataAddress;
                    int byteIndex = registerOffset * 2;
                    
                    // 对于String类型，如果超出字符串实际内容（遇到结束符后），返回0
                    if (dataType == "String" && byteIndex < dataBytes.Length)
                    {
                        // 找到第一个0的位置（字符串结束符）
                        int stringEndIndex = Array.IndexOf(dataBytes, (byte)0);
                        if (stringEndIndex >= 0 && byteIndex > stringEndIndex)
                        {
                            // 已经超出字符串内容，返回0
                            byte0 = 0;
                            byte1 = 0;
                        }
                        else
                        {
                            byte0 = dataBytes[byteIndex];
                            byte1 = byteIndex + 1 < dataBytes.Length ? dataBytes[byteIndex + 1] : (byte)0;
                        }
                    }
                    else if (byteIndex < dataBytes.Length)
                    {
                        byte0 = dataBytes[byteIndex];
                        byte1 = byteIndex + 1 < dataBytes.Length ? dataBytes[byteIndex + 1] : (byte)0;
                    }
                    else
                    {
                        byte0 = 0;
                        byte1 = 0;
                    }
                    break;
                }
            }

            response[offset] = byte0;
            response[offset + 1] = byte1;
        }

        return response;
    }

    /// <summary>
    /// 获取数据类型占用的寄存器数量
    /// </summary>
    private int GetRegisterCount(string dataType, int byteLength)
    {
        if (dataType == "String")
        {
            // String类型根据实际字节长度计算寄存器数量
            return (byteLength + 1) / 2;  // 向上取整，每个寄存器2字节
        }

        return dataType switch
        {
            "Int" => 2,    // 4字节 = 2个寄存器
            "Short" => 1,  // 2字节 = 1个寄存器
            "Float" => 2,  // 4字节 = 2个寄存器
            "Double" => 4, // 8字节 = 4个寄存器
            _ => 1
        };
    }

    /// <summary>
    /// 生成读取线圈状态的响应
    /// </summary>
    private byte[] GenerateReadCoilsResponse(ushort transactionId, byte unitId, ushort startAddress, ushort quantity)
    {
        // 计算需要的字节数
        byte byteCount = (byte)((quantity + 7) / 8);
        ushort length = (ushort)(3 + byteCount);

        byte[] response = new byte[9 + byteCount];
        
        // MBAP头
        response[0] = (byte)(transactionId >> 8);
        response[1] = (byte)(transactionId & 0xFF);
        response[2] = 0x00;
        response[3] = 0x00;
        response[4] = (byte)(length >> 8);
        response[5] = (byte)(length & 0xFF);
        response[6] = unitId;
        response[7] = 0x01; // 功能码（读取线圈）
        response[8] = byteCount;

        // 初始化所有字节为0
        for (int i = 9; i < response.Length; i++)
        {
            response[i] = 0x00;
        }

        // 填充线圈数据（从配置的数据中读取，如果没有配置则返回0）
        // 线圈数据按位打包，每个字节包含8个线圈
        for (int i = 0; i < quantity; i++)
        {
            ushort address = (ushort)(startAddress + i);
            bool state = coilStates.ContainsKey(address) ? coilStates[address] : false;
            
            int byteIndex = i / 8;
            int bitIndex = i % 8;
            int responseIndex = 9 + byteIndex;
            
            if (state)
            {
                response[responseIndex] |= (byte)(1 << bitIndex);
            }
        }

        return response;
    }

    /// <summary>
    /// 生成 Modbus 错误响应
    /// </summary>
    private byte[] GenerateModbusErrorResponse(ushort transactionId, byte unitId, byte functionCode, byte exceptionCode)
    {
        byte[] response = new byte[9];
        
        // MBAP头
        response[0] = (byte)(transactionId >> 8);
        response[1] = (byte)(transactionId & 0xFF);
        response[2] = 0x00;
        response[3] = 0x00;
        response[4] = 0x00; // 长度高字节
        response[5] = 0x03; // 长度低字节 (3 = 单元ID + 功能码 + 异常码)
        response[6] = unitId;
        response[7] = (byte)(functionCode | 0x80); // 错误响应：功能码最高位为1
        response[8] = exceptionCode;

        return response;
    }

    private void StopServer()
    {
        try
        {
            isRunning = false;
            cancellationTokenSource?.Cancel();

            // 关闭所有客户端连接
            foreach (var client in connectedClients.ToList())
            {
                try
                {
                    client.Close();
                }
                catch { }
            }
            connectedClients.Clear();

            // 停止监听器
            tcpListener?.Stop();

            UpdateUI();
            txtStatus.Text = "已停止";
            AddLog("服务器已停止");
            UpdateClientList();
        }
        catch (Exception ex)
        {
            AddLog($"停止服务器时出错: {ex.Message}");
        }
    }

    private void UpdateUI()
    {
        btnStart.Enabled = !isRunning;
        btnStop.Enabled = isRunning;
        txtPort.Enabled = !isRunning;
        txtIP.Enabled = !isRunning;
    }

    private void UpdateClientList()
    {
        listBoxClients.Items.Clear();
        foreach (var client in connectedClients)
        {
            string endPoint = client.Client.RemoteEndPoint?.ToString() ?? "未知";
            listBoxClients.Items.Add(endPoint);
        }
        listBoxClients.Items.Add($"总计: {connectedClients.Count} 个客户端");
    }

    private void AddLog(string message)
    {
        if (InvokeRequired)
        {
            this.Invoke((MethodInvoker)delegate
            {
                AddLog(message);
            });
            return;
        }

        string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        txtLog.AppendText(logMessage + Environment.NewLine);
        txtLog.SelectionStart = txtLog.Text.Length;
        txtLog.ScrollToCaret();
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (isRunning)
        {
            StopServer();
        }
    }
}