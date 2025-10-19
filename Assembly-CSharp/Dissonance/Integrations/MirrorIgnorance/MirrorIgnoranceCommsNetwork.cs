using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Dissonance.Datastructures;
using Dissonance.Extensions;
using Dissonance.Networking;
using JetBrains.Annotations;
using UnityEngine;

namespace Dissonance.Integrations.MirrorIgnorance
{
	// Token: 0x02000C7A RID: 3194
	[HelpURL("https://placeholder-software.co.uk/dissonance/docs/Basics/Quick-Start-MirrorIgnorance/")]
	public class MirrorIgnoranceCommsNetwork : BaseCommsNetwork<GClass1277, GClass1276, GStruct117, Unit, Unit>
	{
		// Token: 0x060062EE RID: 25326 RVA: 0x001B9E71 File Offset: 0x001B8071
		public override GClass1277 CreateServer(Unit details)
		{
			return new GClass1277(this);
		}

		// Token: 0x060062EF RID: 25327 RVA: 0x001B9E79 File Offset: 0x001B8079
		public override GClass1276 CreateClient(Unit details)
		{
			return new GClass1276(this);
		}

		// Token: 0x060062F0 RID: 25328 RVA: 0x00416248 File Offset: 0x00414448
		public override void Update()
		{
			if (base.IsInitialized)
			{
				if (this.Activated)
				{
					bool active = GClass3065.Default.Active;
					if (base.Mode.IsServerEnabled() != active || !base.Mode.IsClientEnabled())
					{
						base.RunAsClient(Unit.None);
					}
				}
				else if (base.Mode != NetworkMode.None)
				{
					base.Stop();
					this._loopbackQueue.Clear();
				}
				for (int i = 0; i < this._loopbackQueue.Count; i++)
				{
					GClass1276 client = base.Client;
					if (client != null)
					{
						client.NetworkReceivedPacket(this._loopbackQueue[i]);
					}
					this._loopbackBuffers.Put(this._loopbackQueue[i].Array);
				}
				this._loopbackQueue.Clear();
			}
			base.Update();
		}

		// Token: 0x060062F1 RID: 25329 RVA: 0x001B9E81 File Offset: 0x001B8081
		public override void Initialize()
		{
			GClass3065.Default.AddMessageListener(this.TypeCode, new Action<GStruct416>(MirrorIgnoranceCommsNetwork.NullMessageReceivedHandler));
			base.Initialize();
		}

		// Token: 0x060062F2 RID: 25330 RVA: 0x00416318 File Offset: 0x00414518
		public bool PreprocessPacketToClient(ArraySegment<byte> packet, GStruct117 destination)
		{
			if (base.Server == null)
			{
				throw this.Log.CreatePossibleBugException("server packet preprocessing running, but this peer is not a server", "8f9dc0a0-1b48-4a7f-9bb6-f767b2542ab1");
			}
			if (base.Client == null)
			{
				return false;
			}
			if (GClass3064.Default.Connection != destination.Connection)
			{
				return false;
			}
			if (base.Client != null)
			{
				this._loopbackQueue.Add(packet.CopyToSegment(this._loopbackBuffers.Get(), 0));
			}
			return true;
		}

		// Token: 0x060062F3 RID: 25331 RVA: 0x00416388 File Offset: 0x00414588
		public bool PreprocessPacketToServer(ArraySegment<byte> packet)
		{
			if (base.Client == null)
			{
				throw this.Log.CreatePossibleBugException("client packet processing running, but this peer is not a client", "dd75dce4-e85c-4bb3-96ec-3a3636cc4fbe");
			}
			if (base.Server == null)
			{
				return false;
			}
			base.Server.NetworkReceivedPacket(new GStruct117(GClass3064.Default.Connection), packet);
			return true;
		}

		// Token: 0x060062F4 RID: 25332 RVA: 0x004163DC File Offset: 0x004145DC
		public static void NullMessageReceivedHandler([NotNull] GStruct416 netmsg)
		{
			if (Logs.GetLogLevel(LogCategory.Network) <= LogLevel.Trace)
			{
				Debug.Log("Discarding Dissonance network message");
			}
			EFTReaderClass eftreaderClass = new EFTReaderClass(netmsg.buffer);
			int num = (int)eftreaderClass.ReadUInt();
			for (int i = 0; i < num; i++)
			{
				eftreaderClass.ReadByte();
			}
		}

		// Token: 0x060062F5 RID: 25333 RVA: 0x00416424 File Offset: 0x00414624
		public ArraySegment<byte> CopyToArraySegment([NotNull] EFTReaderClass msg, ArraySegment<byte> segment)
		{
			if (msg == null)
			{
				throw new ArgumentNullException("msg");
			}
			byte[] array = segment.Array;
			if (array == null)
			{
				throw new ArgumentNullException("segment");
			}
			int num = (int)msg.ReadUInt();
			if (num > segment.Count)
			{
				throw this.Log.CreatePossibleBugException("receive buffer is too small", "A7387195-BF3D-4796-A362-6C64BB546445");
			}
			for (int i = 0; i < num; i++)
			{
				array[segment.Offset + i] = msg.ReadByte();
			}
			return new ArraySegment<byte>(array, segment.Offset, num);
		}

		// Token: 0x060062F6 RID: 25334 RVA: 0x004164A8 File Offset: 0x004146A8
		public int CopyPacketToNetworkWriter(ArraySegment<byte> packet, [NotNull] EFTWriterClass writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			byte[] array = packet.Array;
			if (array == null)
			{
				throw new ArgumentNullException("packet");
			}
			writer.Reset();
			writer.WriteShort(this.TypeCode);
			writer.WriteUInt((uint)packet.Count);
			for (int i = 0; i < packet.Count; i++)
			{
				writer.WriteByte(array[packet.Offset + i]);
			}
			return writer.Position;
		}

		// Token: 0x04005833 RID: 22579
		public short TypeCode = 18385;

		// Token: 0x04005834 RID: 22580
		public bool Activated = true;

		// Token: 0x04005835 RID: 22581
		private readonly ConcurrentPool<byte[]> _loopbackBuffers = new ConcurrentPool<byte[]>(8, new Func<byte[]>(MirrorIgnoranceCommsNetwork.Class902.class902_0.ctor>b__13_0));

		// Token: 0x04005836 RID: 22582
		private readonly List<ArraySegment<byte>> _loopbackQueue = new List<ArraySegment<byte>>();

		// Token: 0x02002751 RID: 10065
		[CompilerGenerated]
		[Serializable]
		public class Class902
		{
			// Token: 0x06011C1D RID: 72733 RVA: 0x00238D01 File Offset: 0x00236F01
			public byte[] ctor>b__13_0()
			{
				return new byte[1024];
			}

			// Token: 0x0400E436 RID: 58422
			public static readonly MirrorIgnoranceCommsNetwork.Class902 class902_0 = new MirrorIgnoranceCommsNetwork.Class902();

			// Token: 0x0400E437 RID: 58423
			public static Func<byte[]> func_0;
		}
	}
}
