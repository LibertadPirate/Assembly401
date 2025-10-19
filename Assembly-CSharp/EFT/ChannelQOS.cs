using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F4F RID: 3919
	[Serializable]
	public class ChannelQOS
	{
		// Token: 0x06007AE6 RID: 31462 RVA: 0x001CA422 File Offset: 0x001C8622
		public ChannelQOS(QosType value)
		{
			this.m_Type = value;
			this.m_BelongsSharedOrderChannel = false;
		}

		// Token: 0x06007AE7 RID: 31463 RVA: 0x001CA438 File Offset: 0x001C8638
		public ChannelQOS()
		{
			this.m_Type = QosType.Unreliable;
			this.m_BelongsSharedOrderChannel = false;
		}

		// Token: 0x06007AE8 RID: 31464 RVA: 0x001CA44E File Offset: 0x001C864E
		public ChannelQOS(ChannelQOS channel)
		{
			if (channel == null)
			{
				throw new NullReferenceException("channel is not defined");
			}
			this.m_Type = channel.m_Type;
			this.m_BelongsSharedOrderChannel = channel.m_BelongsSharedOrderChannel;
		}

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06007AE9 RID: 31465 RVA: 0x001CA47C File Offset: 0x001C867C
		public QosType QOS
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06007AEA RID: 31466 RVA: 0x001CA484 File Offset: 0x001C8684
		public bool BelongsToSharedOrderChannel
		{
			get
			{
				return this.m_BelongsSharedOrderChannel;
			}
		}

		// Token: 0x0400671D RID: 26397
		[SerializeField]
		public QosType m_Type;

		// Token: 0x0400671E RID: 26398
		[SerializeField]
		public bool m_BelongsSharedOrderChannel;
	}
}
