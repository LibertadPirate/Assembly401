using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Network;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F32 RID: 3890
	public abstract class AbstractSession : MonoBehaviour
	{
		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x060079CA RID: 31178 RVA: 0x001C9687 File Offset: 0x001C7887
		// (set) Token: 0x060079CB RID: 31179 RVA: 0x001C968F File Offset: 0x001C788F
		public EMemberCategory MemberCategory { get; set; }

		// Token: 0x060079CC RID: 31180 RVA: 0x001C9698 File Offset: 0x001C7898
		public static T CreateSession<T>(Transform parent, string name, string profileId, string token) where T : AbstractSession
		{
			T t = new GameObject
			{
				name = name,
				transform = 
				{
					parent = parent
				}
			}.AddComponent<T>();
			t.ProfileId = profileId;
			t.Token = token;
			return t;
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x060079CD RID: 31181 RVA: 0x001C96CF File Offset: 0x001C78CF
		// (set) Token: 0x060079CE RID: 31182 RVA: 0x001C96D7 File Offset: 0x001C78D7
		public string ProfileId { get; set; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x060079CF RID: 31183 RVA: 0x001C96E0 File Offset: 0x001C78E0
		// (set) Token: 0x060079D0 RID: 31184 RVA: 0x001C96E8 File Offset: 0x001C78E8
		public string Token { get; set; }

		// Token: 0x060079D1 RID: 31185 RVA: 0x001C96F1 File Offset: 0x001C78F1
		public virtual void ProfileResourcesLoadProgress(int id, float progress)
		{
		}

		// Token: 0x060079D2 RID: 31186 RVA: 0x001C96F3 File Offset: 0x001C78F3
		public virtual void OnDestroy()
		{
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x060079D3 RID: 31187 RVA: 0x001C96F5 File Offset: 0x001C78F5
		// (set) Token: 0x060079D4 RID: 31188 RVA: 0x004656B8 File Offset: 0x004638B8
		public GClass3071 Connection
		{
			get
			{
				return this.gclass3071_0;
			}
			set
			{
				if (value == null)
				{
					GClass3071 gclass = this.gclass3071_0;
					if (gclass != null)
					{
						gclass.RemoveMessageListener(new Action<NetworkChannel, short, byte[], int>(this.method_0));
					}
					this.gclass3071_0 = value;
					return;
				}
				this.gclass3071_0 = value;
				this.gclass3071_0.AddMessageListener(new Action<NetworkChannel, short, byte[], int>(this.method_0));
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x060079D5 RID: 31189 RVA: 0x001C96FD File Offset: 0x001C78FD
		// (set) Token: 0x060079D6 RID: 31190 RVA: 0x001C9705 File Offset: 0x001C7905
		public GClass3066 NetworkCryptography { get; set; }

		// Token: 0x060079D7 RID: 31191 RVA: 0x0046570C File Offset: 0x0046390C
		public void method_0(NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
		{
			Action<NetworkChannel, short, byte[], int> action;
			if (this.dictionary_0.TryGetValue(messageType, out action))
			{
				ArraySegment<byte> arraySegment = this.NetworkCryptography.Decrypt(buffer, 0, bufferCount);
				action(channel, messageType, arraySegment.Array, arraySegment.Count);
			}
		}

		// Token: 0x060079D8 RID: 31192 RVA: 0x00465750 File Offset: 0x00463950
		public void AddMessageListener(NetworkMessageType messageType, Action listener)
		{
			AbstractSession.Class1108 @class = new AbstractSession.Class1108();
			@class.listener = listener;
			this.AddMessageListener(messageType, new Action<NetworkChannel, short, byte[], int>(@class.method_0));
		}

		// Token: 0x060079D9 RID: 31193 RVA: 0x00465780 File Offset: 0x00463980
		public void AddMessageListener(NetworkMessageType messageType, Action<byte[], int> listener)
		{
			AbstractSession.Class1109 @class = new AbstractSession.Class1109();
			@class.listener = listener;
			this.AddMessageListener(messageType, new Action<NetworkChannel, short, byte[], int>(@class.method_0));
		}

		// Token: 0x060079DA RID: 31194 RVA: 0x004657B0 File Offset: 0x004639B0
		public void AddMessageListener(NetworkMessageType messageType, Action<GStruct416> listener)
		{
			AbstractSession.Class1110 @class = new AbstractSession.Class1110();
			@class.listener = listener;
			@class.abstractSession_0 = this;
			this.AddMessageListener(messageType, new Action<NetworkChannel, short, byte[], int>(@class.method_0));
		}

		// Token: 0x060079DB RID: 31195 RVA: 0x004657E4 File Offset: 0x004639E4
		public void AddMessageListener(NetworkMessageType messageType, Action<NetworkChannel, short, byte[], int> listener)
		{
			if (this.dictionary_0.ContainsKey((short)messageType))
			{
				throw new Exception("Can't add, listener exists");
			}
			this.dictionary_0.Add((short)messageType, listener);
		}

		// Token: 0x060079DC RID: 31196 RVA: 0x0046581C File Offset: 0x00463A1C
		public void RemoveMessageListener(NetworkMessageType messageType)
		{
			if (!this.dictionary_0.ContainsKey((short)messageType))
			{
				throw new Exception(string.Format("Can't remove, listener '{0}' does not exist", (short)messageType));
			}
			this.dictionary_0.Remove((short)messageType);
		}

		// Token: 0x060079DD RID: 31197 RVA: 0x001C970E File Offset: 0x001C790E
		public void Send(NetworkChannel channel, NetworkMessageType messageType)
		{
			this.Send(channel, messageType, Array.Empty<byte>(), 0, 0);
		}

		// Token: 0x060079DE RID: 31198 RVA: 0x0046585C File Offset: 0x00463A5C
		public void Send(NetworkChannel channel, NetworkMessageType messageType, GInterface382 message)
		{
			using (GClass1288 gclass = GClass1291.Get())
			{
				message.Serialize(gclass);
				this.Send(channel, messageType, gclass);
			}
		}

		// Token: 0x060079DF RID: 31199 RVA: 0x001C971F File Offset: 0x001C791F
		public void Send(NetworkChannel channel, NetworkMessageType messageType, ArraySegment<byte> buffer)
		{
			this.Send(channel, messageType, buffer.Array, buffer.Offset, buffer.Count);
		}

		// Token: 0x060079E0 RID: 31200 RVA: 0x004658A0 File Offset: 0x00463AA0
		public void Send(NetworkChannel channel, NetworkMessageType messageType, byte[] buffer, int bufferOffset, int bufferCount)
		{
			if (this.Connection == null)
			{
				return;
			}
			ArraySegment<byte> arraySegment = this.NetworkCryptography.Encrypt(buffer, bufferOffset, bufferCount);
			this.Connection.Send(channel, (short)messageType, arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		}

		// Token: 0x060079E1 RID: 31201 RVA: 0x001C973E File Offset: 0x001C793E
		public AbstractSession()
		{
		}

		// Token: 0x0400667C RID: 26236
		[CompilerGenerated]
		private EMemberCategory ememberCategory_0;

		// Token: 0x0400667D RID: 26237
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0400667E RID: 26238
		[CompilerGenerated]
		private string string_1;

		// Token: 0x0400667F RID: 26239
		private readonly Dictionary<short, Action<NetworkChannel, short, byte[], int>> dictionary_0 = new Dictionary<short, Action<NetworkChannel, short, byte[], int>>();

		// Token: 0x04006680 RID: 26240
		private GClass3071 gclass3071_0;

		// Token: 0x04006681 RID: 26241
		[CompilerGenerated]
		private GClass3066 gclass3066_0;

		// Token: 0x02002899 RID: 10393
		[CompilerGenerated]
		public class Class1108
		{
			// Token: 0x060120B8 RID: 73912 RVA: 0x0023C278 File Offset: 0x0023A478
			public void method_0(NetworkChannel channel, short type, byte[] buffer, int bufferCount)
			{
				this.listener();
			}

			// Token: 0x0400E921 RID: 59681
			public Action listener;
		}

		// Token: 0x0200289A RID: 10394
		[CompilerGenerated]
		public class Class1109
		{
			// Token: 0x060120BA RID: 73914 RVA: 0x0023C28D File Offset: 0x0023A48D
			public void method_0(NetworkChannel channel, short type, byte[] buffer, int bufferCount)
			{
				this.listener(buffer, bufferCount);
			}

			// Token: 0x0400E922 RID: 59682
			public Action<byte[], int> listener;
		}

		// Token: 0x0200289B RID: 10395
		[CompilerGenerated]
		public class Class1110
		{
			// Token: 0x060120BC RID: 73916 RVA: 0x0067AC18 File Offset: 0x00678E18
			public void method_0(NetworkChannel channel, short type, byte[] buffer, int bufferCount)
			{
				this.listener(new GStruct416
				{
					Connection = this.abstractSession_0.Connection,
					Channel = channel,
					MessageType = type,
					buffer = new ArraySegment<byte>(buffer, 0, bufferCount)
				});
			}

			// Token: 0x0400E923 RID: 59683
			public Action<GStruct416> listener;

			// Token: 0x0400E924 RID: 59684
			public AbstractSession abstractSession_0;
		}
	}
}
