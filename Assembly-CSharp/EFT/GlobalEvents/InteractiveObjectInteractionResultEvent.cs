using System;
using EFT.Interactive;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B9C RID: 7068
	public class InteractiveObjectInteractionResultEvent : SyncEventFromServer
	{
		// Token: 0x17002496 RID: 9366
		// (get) Token: 0x0600D69A RID: 54938 RVA: 0x00206146 File Offset: 0x00204346
		// (set) Token: 0x0600D69B RID: 54939 RVA: 0x0020614E File Offset: 0x0020434E
		public EDoorState InteractionResult { get; set; }

		// Token: 0x17002497 RID: 9367
		// (get) Token: 0x0600D69C RID: 54940 RVA: 0x00206157 File Offset: 0x00204357
		// (set) Token: 0x0600D69D RID: 54941 RVA: 0x0020615F File Offset: 0x0020435F
		public string ObjectID { get; set; }

		// Token: 0x17002498 RID: 9368
		// (get) Token: 0x0600D69E RID: 54942 RVA: 0x00206168 File Offset: 0x00204368
		// (set) Token: 0x0600D69F RID: 54943 RVA: 0x00206170 File Offset: 0x00204370
		public Vector3 Position { get; set; }

		// Token: 0x17002499 RID: 9369
		// (get) Token: 0x0600D6A0 RID: 54944 RVA: 0x00206179 File Offset: 0x00204379
		// (set) Token: 0x0600D6A1 RID: 54945 RVA: 0x00206181 File Offset: 0x00204381
		public bool Operatable { get; set; }

		// Token: 0x0600D6A2 RID: 54946 RVA: 0x0020618A File Offset: 0x0020438A
		public void Invoke(WorldInteractiveObject interactiveObject, EDoorState result)
		{
			this.ObjectID = interactiveObject.Id;
			this.InteractionResult = result;
			this.Position = interactiveObject.transform.position;
			this.Operatable = interactiveObject.Operatable;
			base.Invoke();
		}

		// Token: 0x0600D6A3 RID: 54947 RVA: 0x002061C2 File Offset: 0x002043C2
		public override void Reset()
		{
			this.ObjectID = string.Empty;
			this.Position = Vector3.zero;
		}

		// Token: 0x0600D6A4 RID: 54948 RVA: 0x002061DA File Offset: 0x002043DA
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write((byte)this.InteractionResult);
			writerStream.Write(this.ObjectID);
			writerStream.Write(this.Position);
			writerStream.Write(this.Operatable);
		}

		// Token: 0x0600D6A5 RID: 54949 RVA: 0x00206210 File Offset: 0x00204410
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.InteractionResult = (EDoorState)readerStream.ReadByte();
			this.ObjectID = readerStream.ReadString(new uint?(1600U));
			this.Position = readerStream.ReadVector3();
			this.Operatable = readerStream.ReadBool();
		}
	}
}
