using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F4D RID: 3917
	[Serializable]
	public class HostTopology
	{
		// Token: 0x06007A98 RID: 31384 RVA: 0x00465CA8 File Offset: 0x00463EA8
		public HostTopology(ConnectionConfig defaultConfig, int maxDefaultConnections)
		{
			if (defaultConfig == null)
			{
				throw new NullReferenceException("config is not defined");
			}
			if (maxDefaultConnections <= 0)
			{
				throw new ArgumentOutOfRangeException("maxConnections", "Number of connections should be > 0");
			}
			if (maxDefaultConnections >= 65535)
			{
				throw new ArgumentOutOfRangeException("maxConnections", "Number of connections should be < 65535");
			}
			ConnectionConfig.Validate(defaultConfig);
			this.m_DefConfig = new ConnectionConfig(defaultConfig);
			this.m_MaxDefConnections = maxDefaultConnections;
		}

		// Token: 0x06007A99 RID: 31385 RVA: 0x001CA0BD File Offset: 0x001C82BD
		public HostTopology()
		{
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06007A9A RID: 31386 RVA: 0x001CA0F1 File Offset: 0x001C82F1
		public ConnectionConfig DefaultConfig
		{
			get
			{
				return this.m_DefConfig;
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06007A9B RID: 31387 RVA: 0x001CA0F9 File Offset: 0x001C82F9
		public int MaxDefaultConnections
		{
			get
			{
				return this.m_MaxDefConnections;
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06007A9C RID: 31388 RVA: 0x001CA101 File Offset: 0x001C8301
		public int SpecialConnectionConfigsCount
		{
			get
			{
				return this.m_SpecialConnections.Count;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06007A9D RID: 31389 RVA: 0x001CA10E File Offset: 0x001C830E
		public List<ConnectionConfig> SpecialConnectionConfigs
		{
			get
			{
				return this.m_SpecialConnections;
			}
		}

		// Token: 0x06007A9E RID: 31390 RVA: 0x001CA116 File Offset: 0x001C8316
		public ConnectionConfig GetSpecialConnectionConfig(int i)
		{
			if (i > this.m_SpecialConnections.Count || i == 0)
			{
				throw new ArgumentException("special configuration index is out of valid range");
			}
			return this.m_SpecialConnections[i - 1];
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06007A9F RID: 31391 RVA: 0x001CA142 File Offset: 0x001C8342
		// (set) Token: 0x06007AA0 RID: 31392 RVA: 0x001CA14A File Offset: 0x001C834A
		public ushort ReceivedMessagePoolSize
		{
			get
			{
				return this.m_ReceivedMessagePoolSize;
			}
			set
			{
				this.m_ReceivedMessagePoolSize = value;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06007AA1 RID: 31393 RVA: 0x001CA153 File Offset: 0x001C8353
		// (set) Token: 0x06007AA2 RID: 31394 RVA: 0x001CA15B File Offset: 0x001C835B
		public ushort SentMessagePoolSize
		{
			get
			{
				return this.m_SentMessagePoolSize;
			}
			set
			{
				this.m_SentMessagePoolSize = value;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06007AA3 RID: 31395 RVA: 0x001CA164 File Offset: 0x001C8364
		// (set) Token: 0x06007AA4 RID: 31396 RVA: 0x001CA16C File Offset: 0x001C836C
		public float MessagePoolSizeGrowthFactor
		{
			get
			{
				return this.m_MessagePoolSizeGrowthFactor;
			}
			set
			{
				if ((double)value <= 0.5 || (double)value > 1.0)
				{
					throw new ArgumentException("pool growth factor should be varied between 0.5 and 1.0");
				}
				this.m_MessagePoolSizeGrowthFactor = value;
			}
		}

		// Token: 0x06007AA5 RID: 31397 RVA: 0x00465D3C File Offset: 0x00463F3C
		public int AddSpecialConnectionConfig(ConnectionConfig config)
		{
			if (this.m_MaxDefConnections + this.m_SpecialConnections.Count + 1 >= 65535)
			{
				throw new ArgumentOutOfRangeException("maxConnections", "Number of connections should be < 65535");
			}
			this.m_SpecialConnections.Add(new ConnectionConfig(config));
			return this.m_SpecialConnections.Count;
		}

		// Token: 0x040066FA RID: 26362
		[SerializeField]
		public ConnectionConfig m_DefConfig;

		// Token: 0x040066FB RID: 26363
		[SerializeField]
		public int m_MaxDefConnections;

		// Token: 0x040066FC RID: 26364
		[SerializeField]
		public List<ConnectionConfig> m_SpecialConnections = new List<ConnectionConfig>();

		// Token: 0x040066FD RID: 26365
		[SerializeField]
		public ushort m_ReceivedMessagePoolSize = 1024;

		// Token: 0x040066FE RID: 26366
		[SerializeField]
		public ushort m_SentMessagePoolSize = 1024;

		// Token: 0x040066FF RID: 26367
		[SerializeField]
		public float m_MessagePoolSizeGrowthFactor = 0.75f;
	}
}
