using System;
using System.Linq;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem.GameEvents
{
	// Token: 0x02000B5F RID: 2911
	public class AudioGameEventsController : MonoBehaviour
	{
		// Token: 0x06005BF4 RID: 23540 RVA: 0x001B5A70 File Offset: 0x001B3C70
		public void Init()
		{
			this.ginterface107_0 = new GClass1194();
			this.ginterface104_0 = LocationScene.GetAllObjectsNoBehaviour<GInterface104>().ToArray<GInterface104>();
		}

		// Token: 0x06005BF5 RID: 23541 RVA: 0x001B5A8D File Offset: 0x001B3C8D
		public GInterface108 method_0(EEventType eventType)
		{
			if (eventType == EEventType.Halloween)
			{
				return this.ginterface107_0.CreateHalloweenEventPlayer();
			}
			if (eventType != EEventType.Christmas)
			{
				return this.ginterface107_0.CreateFakeEventPlayer();
			}
			return this.ginterface107_0.CreateChristmasEventPlayer();
		}

		// Token: 0x06005BF6 RID: 23542 RVA: 0x001B5ABA File Offset: 0x001B3CBA
		public void RunEvent(EEventType eventType)
		{
			this.method_1(eventType);
			GInterface108 ginterface = this.ginterface108_0;
			if (ginterface != null)
			{
				ginterface.Stop();
			}
			this.ginterface108_0 = this.method_0(eventType);
			this.ginterface108_0.Run();
		}

		// Token: 0x06005BF7 RID: 23543 RVA: 0x001B5AEC File Offset: 0x001B3CEC
		public void StopCurrentEvent()
		{
			GInterface108 ginterface = this.ginterface108_0;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Stop();
		}

		// Token: 0x06005BF8 RID: 23544 RVA: 0x003F2118 File Offset: 0x003F0318
		public void method_1(EEventType eventType)
		{
			GInterface104[] array = this.ginterface104_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ChangeSoundContent(eventType);
			}
		}

		// Token: 0x06005BF9 RID: 23545 RVA: 0x001B5AFE File Offset: 0x001B3CFE
		public void OnDestroy()
		{
			this.StopCurrentEvent();
		}

		// Token: 0x04005137 RID: 20791
		private GInterface104[] ginterface104_0 = Array.Empty<GInterface104>();

		// Token: 0x04005138 RID: 20792
		private GInterface108 ginterface108_0;

		// Token: 0x04005139 RID: 20793
		private GInterface107 ginterface107_0;
	}
}
