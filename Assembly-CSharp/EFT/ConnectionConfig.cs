using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F4E RID: 3918
	[Serializable]
	public class ConnectionConfig
	{
		// Token: 0x06007AA6 RID: 31398 RVA: 0x00465D90 File Offset: 0x00463F90
		public ConnectionConfig()
		{
			this.m_PacketSize = 1440;
			this.m_FragmentSize = 500;
			this.m_ResendTimeout = 1200U;
			this.m_DisconnectTimeout = 2000U;
			this.m_ConnectTimeout = 2000U;
			this.m_MinUpdateTimeout = 10U;
			this.m_PingTimeout = 500U;
			this.m_ReducedPingTimeout = 100U;
			this.m_AllCostTimeout = 20U;
			this.m_NetworkDropThreshold = 5;
			this.m_OverflowDropThreshold = 5;
			this.m_MaxConnectionAttempt = 10;
			this.m_AckDelay = 33U;
			this.m_SendDelay = 10U;
			this.m_MaxCombinedReliableMessageSize = 100;
			this.m_MaxCombinedReliableMessageCount = 10;
			this.m_MaxSentMessageQueueSize = 512;
			this.m_AcksType = ConnectionAcksType.Acks32;
			this.m_UsePlatformSpecificProtocols = false;
			this.m_InitialBandwidth = 0U;
			this.m_BandwidthPeakFactor = 2f;
			this.m_WebSocketReceiveBufferMaxSize = 0;
			this.m_UdpSocketReceiveBufferMaxSize = 0U;
			this.m_SSLCertFilePath = null;
			this.m_SSLPrivateKeyFilePath = null;
			this.m_SSLCAFilePath = null;
		}

		// Token: 0x06007AA7 RID: 31399 RVA: 0x00465E98 File Offset: 0x00464098
		public ConnectionConfig(ConnectionConfig config)
		{
			if (config == null)
			{
				throw new NullReferenceException("config is not defined");
			}
			this.m_PacketSize = config.m_PacketSize;
			this.m_FragmentSize = config.m_FragmentSize;
			this.m_ResendTimeout = config.m_ResendTimeout;
			this.m_DisconnectTimeout = config.m_DisconnectTimeout;
			this.m_ConnectTimeout = config.m_ConnectTimeout;
			this.m_MinUpdateTimeout = config.m_MinUpdateTimeout;
			this.m_PingTimeout = config.m_PingTimeout;
			this.m_ReducedPingTimeout = config.m_ReducedPingTimeout;
			this.m_AllCostTimeout = config.m_AllCostTimeout;
			this.m_NetworkDropThreshold = config.m_NetworkDropThreshold;
			this.m_OverflowDropThreshold = config.m_OverflowDropThreshold;
			this.m_MaxConnectionAttempt = config.m_MaxConnectionAttempt;
			this.m_AckDelay = config.m_AckDelay;
			this.m_SendDelay = config.m_SendDelay;
			this.m_MaxCombinedReliableMessageSize = config.MaxCombinedReliableMessageSize;
			this.m_MaxCombinedReliableMessageCount = config.m_MaxCombinedReliableMessageCount;
			this.m_MaxSentMessageQueueSize = config.m_MaxSentMessageQueueSize;
			this.m_AcksType = config.m_AcksType;
			this.m_UsePlatformSpecificProtocols = config.m_UsePlatformSpecificProtocols;
			this.m_InitialBandwidth = config.m_InitialBandwidth;
			if (this.m_InitialBandwidth == 0U)
			{
				this.m_InitialBandwidth = (uint)(this.m_PacketSize * 1000) / this.m_MinUpdateTimeout;
			}
			this.m_BandwidthPeakFactor = config.m_BandwidthPeakFactor;
			this.m_WebSocketReceiveBufferMaxSize = config.m_WebSocketReceiveBufferMaxSize;
			this.m_UdpSocketReceiveBufferMaxSize = config.m_UdpSocketReceiveBufferMaxSize;
			this.m_SSLCertFilePath = config.m_SSLCertFilePath;
			this.m_SSLPrivateKeyFilePath = config.m_SSLPrivateKeyFilePath;
			this.m_SSLCAFilePath = config.m_SSLCAFilePath;
			foreach (ChannelQOS channel in config.m_Channels)
			{
				this.m_Channels.Add(new ChannelQOS(channel));
			}
			foreach (List<byte> item in config.m_SharedOrderChannels)
			{
				this.m_SharedOrderChannels.Add(item);
			}
		}

		// Token: 0x06007AA8 RID: 31400 RVA: 0x004660C4 File Offset: 0x004642C4
		public static void Validate(ConnectionConfig config)
		{
			if (config.m_PacketSize < 128)
			{
				throw new ArgumentOutOfRangeException("PacketSize should be > " + 128.ToString());
			}
			if (config.m_FragmentSize >= config.m_PacketSize - 128)
			{
				throw new ArgumentOutOfRangeException("FragmentSize should be < PacketSize - " + 128.ToString());
			}
			if (config.m_Channels.Count > 255)
			{
				throw new ArgumentOutOfRangeException("Channels number should be less than 256");
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06007AA9 RID: 31401 RVA: 0x001CA19A File Offset: 0x001C839A
		// (set) Token: 0x06007AAA RID: 31402 RVA: 0x001CA1A2 File Offset: 0x001C83A2
		public ushort PacketSize
		{
			get
			{
				return this.m_PacketSize;
			}
			set
			{
				this.m_PacketSize = value;
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06007AAB RID: 31403 RVA: 0x001CA1AB File Offset: 0x001C83AB
		// (set) Token: 0x06007AAC RID: 31404 RVA: 0x001CA1B3 File Offset: 0x001C83B3
		public ushort FragmentSize
		{
			get
			{
				return this.m_FragmentSize;
			}
			set
			{
				this.m_FragmentSize = value;
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06007AAD RID: 31405 RVA: 0x001CA1BC File Offset: 0x001C83BC
		// (set) Token: 0x06007AAE RID: 31406 RVA: 0x001CA1C4 File Offset: 0x001C83C4
		public uint ResendTimeout
		{
			get
			{
				return this.m_ResendTimeout;
			}
			set
			{
				this.m_ResendTimeout = value;
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06007AAF RID: 31407 RVA: 0x001CA1CD File Offset: 0x001C83CD
		// (set) Token: 0x06007AB0 RID: 31408 RVA: 0x001CA1D5 File Offset: 0x001C83D5
		public uint DisconnectTimeout
		{
			get
			{
				return this.m_DisconnectTimeout;
			}
			set
			{
				this.m_DisconnectTimeout = value;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06007AB1 RID: 31409 RVA: 0x001CA1DE File Offset: 0x001C83DE
		// (set) Token: 0x06007AB2 RID: 31410 RVA: 0x001CA1E6 File Offset: 0x001C83E6
		public uint ConnectTimeout
		{
			get
			{
				return this.m_ConnectTimeout;
			}
			set
			{
				this.m_ConnectTimeout = value;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06007AB3 RID: 31411 RVA: 0x001CA1EF File Offset: 0x001C83EF
		// (set) Token: 0x06007AB4 RID: 31412 RVA: 0x001CA1F7 File Offset: 0x001C83F7
		public uint MinUpdateTimeout
		{
			get
			{
				return this.m_MinUpdateTimeout;
			}
			set
			{
				if (value == 0U)
				{
					throw new ArgumentOutOfRangeException("Minimal update timeout should be > 0");
				}
				this.m_MinUpdateTimeout = value;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06007AB5 RID: 31413 RVA: 0x001CA20E File Offset: 0x001C840E
		// (set) Token: 0x06007AB6 RID: 31414 RVA: 0x001CA216 File Offset: 0x001C8416
		public uint PingTimeout
		{
			get
			{
				return this.m_PingTimeout;
			}
			set
			{
				this.m_PingTimeout = value;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06007AB7 RID: 31415 RVA: 0x001CA21F File Offset: 0x001C841F
		// (set) Token: 0x06007AB8 RID: 31416 RVA: 0x001CA227 File Offset: 0x001C8427
		public uint ReducedPingTimeout
		{
			get
			{
				return this.m_ReducedPingTimeout;
			}
			set
			{
				this.m_ReducedPingTimeout = value;
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06007AB9 RID: 31417 RVA: 0x001CA230 File Offset: 0x001C8430
		// (set) Token: 0x06007ABA RID: 31418 RVA: 0x001CA238 File Offset: 0x001C8438
		public uint AllCostTimeout
		{
			get
			{
				return this.m_AllCostTimeout;
			}
			set
			{
				this.m_AllCostTimeout = value;
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06007ABB RID: 31419 RVA: 0x001CA241 File Offset: 0x001C8441
		// (set) Token: 0x06007ABC RID: 31420 RVA: 0x001CA249 File Offset: 0x001C8449
		public byte NetworkDropThreshold
		{
			get
			{
				return this.m_NetworkDropThreshold;
			}
			set
			{
				this.m_NetworkDropThreshold = value;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06007ABD RID: 31421 RVA: 0x001CA252 File Offset: 0x001C8452
		// (set) Token: 0x06007ABE RID: 31422 RVA: 0x001CA25A File Offset: 0x001C845A
		public byte OverflowDropThreshold
		{
			get
			{
				return this.m_OverflowDropThreshold;
			}
			set
			{
				this.m_OverflowDropThreshold = value;
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06007ABF RID: 31423 RVA: 0x001CA263 File Offset: 0x001C8463
		// (set) Token: 0x06007AC0 RID: 31424 RVA: 0x001CA26B File Offset: 0x001C846B
		public byte MaxConnectionAttempt
		{
			get
			{
				return this.m_MaxConnectionAttempt;
			}
			set
			{
				this.m_MaxConnectionAttempt = value;
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06007AC1 RID: 31425 RVA: 0x001CA274 File Offset: 0x001C8474
		// (set) Token: 0x06007AC2 RID: 31426 RVA: 0x001CA27C File Offset: 0x001C847C
		public uint AckDelay
		{
			get
			{
				return this.m_AckDelay;
			}
			set
			{
				this.m_AckDelay = value;
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06007AC3 RID: 31427 RVA: 0x001CA285 File Offset: 0x001C8485
		// (set) Token: 0x06007AC4 RID: 31428 RVA: 0x001CA28D File Offset: 0x001C848D
		public uint SendDelay
		{
			get
			{
				return this.m_SendDelay;
			}
			set
			{
				this.m_SendDelay = value;
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06007AC5 RID: 31429 RVA: 0x001CA296 File Offset: 0x001C8496
		// (set) Token: 0x06007AC6 RID: 31430 RVA: 0x001CA29E File Offset: 0x001C849E
		public ushort MaxCombinedReliableMessageSize
		{
			get
			{
				return this.m_MaxCombinedReliableMessageSize;
			}
			set
			{
				this.m_MaxCombinedReliableMessageSize = value;
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06007AC7 RID: 31431 RVA: 0x001CA2A7 File Offset: 0x001C84A7
		// (set) Token: 0x06007AC8 RID: 31432 RVA: 0x001CA2AF File Offset: 0x001C84AF
		public ushort MaxCombinedReliableMessageCount
		{
			get
			{
				return this.m_MaxCombinedReliableMessageCount;
			}
			set
			{
				this.m_MaxCombinedReliableMessageCount = value;
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06007AC9 RID: 31433 RVA: 0x001CA2B8 File Offset: 0x001C84B8
		// (set) Token: 0x06007ACA RID: 31434 RVA: 0x001CA2C0 File Offset: 0x001C84C0
		public ushort MaxSentMessageQueueSize
		{
			get
			{
				return this.m_MaxSentMessageQueueSize;
			}
			set
			{
				this.m_MaxSentMessageQueueSize = value;
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06007ACB RID: 31435 RVA: 0x001CA2C9 File Offset: 0x001C84C9
		// (set) Token: 0x06007ACC RID: 31436 RVA: 0x001CA2D1 File Offset: 0x001C84D1
		public ConnectionAcksType AcksType
		{
			get
			{
				return this.m_AcksType;
			}
			set
			{
				this.m_AcksType = value;
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06007ACD RID: 31437 RVA: 0x001CA2DA File Offset: 0x001C84DA
		// (set) Token: 0x06007ACE RID: 31438 RVA: 0x001CA2E8 File Offset: 0x001C84E8
		[Obsolete("IsAcksLong is deprecated. Use AcksType = ConnectionAcksType.Acks64", false)]
		public bool IsAcksLong
		{
			get
			{
				return this.m_AcksType != ConnectionAcksType.Acks32;
			}
			set
			{
				if (value && this.m_AcksType == ConnectionAcksType.Acks32)
				{
					this.m_AcksType = ConnectionAcksType.Acks64;
					return;
				}
				if (value)
				{
					return;
				}
				this.m_AcksType = ConnectionAcksType.Acks32;
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06007ACF RID: 31439 RVA: 0x001CA309 File Offset: 0x001C8509
		// (set) Token: 0x06007AD0 RID: 31440 RVA: 0x001CA311 File Offset: 0x001C8511
		public bool UsePlatformSpecificProtocols
		{
			get
			{
				return this.m_UsePlatformSpecificProtocols;
			}
			set
			{
				if (value && Application.platform != RuntimePlatform.PS4)
				{
					throw new ArgumentOutOfRangeException("Platform specific protocols are not supported on this platform");
				}
				this.m_UsePlatformSpecificProtocols = value;
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06007AD1 RID: 31441 RVA: 0x001CA331 File Offset: 0x001C8531
		// (set) Token: 0x06007AD2 RID: 31442 RVA: 0x001CA339 File Offset: 0x001C8539
		public uint InitialBandwidth
		{
			get
			{
				return this.m_InitialBandwidth;
			}
			set
			{
				this.m_InitialBandwidth = value;
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06007AD3 RID: 31443 RVA: 0x001CA342 File Offset: 0x001C8542
		// (set) Token: 0x06007AD4 RID: 31444 RVA: 0x001CA34A File Offset: 0x001C854A
		public float BandwidthPeakFactor
		{
			get
			{
				return this.m_BandwidthPeakFactor;
			}
			set
			{
				this.m_BandwidthPeakFactor = value;
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06007AD5 RID: 31445 RVA: 0x001CA353 File Offset: 0x001C8553
		// (set) Token: 0x06007AD6 RID: 31446 RVA: 0x001CA35B File Offset: 0x001C855B
		public ushort WebSocketReceiveBufferMaxSize
		{
			get
			{
				return this.m_WebSocketReceiveBufferMaxSize;
			}
			set
			{
				this.m_WebSocketReceiveBufferMaxSize = value;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06007AD7 RID: 31447 RVA: 0x001CA364 File Offset: 0x001C8564
		// (set) Token: 0x06007AD8 RID: 31448 RVA: 0x001CA36C File Offset: 0x001C856C
		public uint UdpSocketReceiveBufferMaxSize
		{
			get
			{
				return this.m_UdpSocketReceiveBufferMaxSize;
			}
			set
			{
				this.m_UdpSocketReceiveBufferMaxSize = value;
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06007AD9 RID: 31449 RVA: 0x001CA375 File Offset: 0x001C8575
		// (set) Token: 0x06007ADA RID: 31450 RVA: 0x001CA37D File Offset: 0x001C857D
		public string SSLCertFilePath
		{
			get
			{
				return this.m_SSLCertFilePath;
			}
			set
			{
				this.m_SSLCertFilePath = value;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06007ADB RID: 31451 RVA: 0x001CA386 File Offset: 0x001C8586
		// (set) Token: 0x06007ADC RID: 31452 RVA: 0x001CA38E File Offset: 0x001C858E
		public string SSLPrivateKeyFilePath
		{
			get
			{
				return this.m_SSLPrivateKeyFilePath;
			}
			set
			{
				this.m_SSLPrivateKeyFilePath = value;
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06007ADD RID: 31453 RVA: 0x001CA397 File Offset: 0x001C8597
		// (set) Token: 0x06007ADE RID: 31454 RVA: 0x001CA39F File Offset: 0x001C859F
		public string SSLCAFilePath
		{
			get
			{
				return this.m_SSLCAFilePath;
			}
			set
			{
				this.m_SSLCAFilePath = value;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06007ADF RID: 31455 RVA: 0x001CA3A8 File Offset: 0x001C85A8
		public int ChannelCount
		{
			get
			{
				return this.m_Channels.Count;
			}
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06007AE0 RID: 31456 RVA: 0x001CA3B5 File Offset: 0x001C85B5
		public int SharedOrderChannelCount
		{
			get
			{
				return this.m_SharedOrderChannels.Count;
			}
		}

		// Token: 0x06007AE1 RID: 31457 RVA: 0x0046614C File Offset: 0x0046434C
		public byte AddChannel(QosType value)
		{
			if (this.m_Channels.Count > 255)
			{
				throw new ArgumentOutOfRangeException("Channels Count should be less than 256");
			}
			if (!Enum.IsDefined(typeof(QosType), value))
			{
				string str = "requested qos type doesn't exist: ";
				int num = (int)value;
				throw new ArgumentOutOfRangeException(str + num.ToString());
			}
			this.m_Channels.Add(new ChannelQOS(value));
			return (byte)(this.m_Channels.Count - 1);
		}

		// Token: 0x06007AE2 RID: 31458 RVA: 0x004661C8 File Offset: 0x004643C8
		public void MakeChannelsSharedOrder(List<byte> channelIndices)
		{
			if (channelIndices == null)
			{
				throw new NullReferenceException("channelIndices must not be null");
			}
			if (channelIndices.Count == 0)
			{
				throw new ArgumentOutOfRangeException("Received empty list of shared order channel indexes");
			}
			byte b = 0;
			while ((int)b < channelIndices.Count)
			{
				byte b2 = channelIndices[(int)b];
				if ((int)b2 >= this.m_Channels.Count)
				{
					throw new ArgumentOutOfRangeException("Shared order channel list contains wrong channel index " + b2.ToString());
				}
				ChannelQOS channelQOS = this.m_Channels[(int)b2];
				if (channelQOS.BelongsToSharedOrderChannel)
				{
					throw new ArgumentException("Channel with index " + b2.ToString() + " has been already included to other shared order channel");
				}
				if (channelQOS.QOS != QosType.Reliable && channelQOS.QOS != QosType.Unreliable)
				{
					throw new ArgumentException("Only Reliable and Unreliable QoS are allowed for shared order channel, wrong channel is with index " + b2.ToString());
				}
				b += 1;
			}
			byte b3 = 0;
			while ((int)b3 < channelIndices.Count)
			{
				this.m_Channels[(int)channelIndices[(int)b3]].m_BelongsSharedOrderChannel = true;
				b3 += 1;
			}
			this.m_SharedOrderChannels.Add(new List<byte>(channelIndices));
		}

		// Token: 0x06007AE3 RID: 31459 RVA: 0x001CA3C2 File Offset: 0x001C85C2
		public QosType GetChannel(byte idx)
		{
			if ((int)idx >= this.m_Channels.Count)
			{
				throw new ArgumentOutOfRangeException("requested index greater than maximum channels count");
			}
			return this.m_Channels[(int)idx].QOS;
		}

		// Token: 0x06007AE4 RID: 31460 RVA: 0x001CA3EE File Offset: 0x001C85EE
		public IList<byte> GetSharedOrderChannels(byte idx)
		{
			if ((int)idx >= this.m_SharedOrderChannels.Count)
			{
				throw new ArgumentOutOfRangeException("requested index greater than maximum shared order channels count");
			}
			return this.m_SharedOrderChannels[(int)idx].AsReadOnly();
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06007AE5 RID: 31461 RVA: 0x001CA41A File Offset: 0x001C861A
		public List<ChannelQOS> Channels
		{
			get
			{
				return this.m_Channels;
			}
		}

		// Token: 0x04006700 RID: 26368
		[NonSerialized]
		public const int G_MinPacketSize = 128;

		// Token: 0x04006701 RID: 26369
		[SerializeField]
		public ushort m_PacketSize;

		// Token: 0x04006702 RID: 26370
		[SerializeField]
		public ushort m_FragmentSize;

		// Token: 0x04006703 RID: 26371
		[SerializeField]
		public uint m_ResendTimeout;

		// Token: 0x04006704 RID: 26372
		[SerializeField]
		public uint m_DisconnectTimeout;

		// Token: 0x04006705 RID: 26373
		[SerializeField]
		public uint m_ConnectTimeout;

		// Token: 0x04006706 RID: 26374
		[SerializeField]
		public uint m_MinUpdateTimeout;

		// Token: 0x04006707 RID: 26375
		[SerializeField]
		public uint m_PingTimeout;

		// Token: 0x04006708 RID: 26376
		[SerializeField]
		public uint m_ReducedPingTimeout;

		// Token: 0x04006709 RID: 26377
		[SerializeField]
		public uint m_AllCostTimeout;

		// Token: 0x0400670A RID: 26378
		[SerializeField]
		public byte m_NetworkDropThreshold;

		// Token: 0x0400670B RID: 26379
		[SerializeField]
		public byte m_OverflowDropThreshold;

		// Token: 0x0400670C RID: 26380
		[SerializeField]
		public byte m_MaxConnectionAttempt;

		// Token: 0x0400670D RID: 26381
		[SerializeField]
		public uint m_AckDelay;

		// Token: 0x0400670E RID: 26382
		[SerializeField]
		public uint m_SendDelay;

		// Token: 0x0400670F RID: 26383
		[SerializeField]
		public ushort m_MaxCombinedReliableMessageSize;

		// Token: 0x04006710 RID: 26384
		[SerializeField]
		public ushort m_MaxCombinedReliableMessageCount;

		// Token: 0x04006711 RID: 26385
		[SerializeField]
		public ushort m_MaxSentMessageQueueSize;

		// Token: 0x04006712 RID: 26386
		[SerializeField]
		public ConnectionAcksType m_AcksType;

		// Token: 0x04006713 RID: 26387
		[SerializeField]
		public bool m_UsePlatformSpecificProtocols;

		// Token: 0x04006714 RID: 26388
		[SerializeField]
		public uint m_InitialBandwidth;

		// Token: 0x04006715 RID: 26389
		[SerializeField]
		public float m_BandwidthPeakFactor;

		// Token: 0x04006716 RID: 26390
		[SerializeField]
		public ushort m_WebSocketReceiveBufferMaxSize;

		// Token: 0x04006717 RID: 26391
		[SerializeField]
		public uint m_UdpSocketReceiveBufferMaxSize;

		// Token: 0x04006718 RID: 26392
		[SerializeField]
		public string m_SSLCertFilePath;

		// Token: 0x04006719 RID: 26393
		[SerializeField]
		public string m_SSLPrivateKeyFilePath;

		// Token: 0x0400671A RID: 26394
		[SerializeField]
		public string m_SSLCAFilePath;

		// Token: 0x0400671B RID: 26395
		[SerializeField]
		public List<ChannelQOS> m_Channels = new List<ChannelQOS>();

		// Token: 0x0400671C RID: 26396
		[SerializeField]
		public List<List<byte>> m_SharedOrderChannels = new List<List<byte>>();
	}
}
