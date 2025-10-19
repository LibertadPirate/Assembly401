using System;
using System.Collections.Generic;
using Diz.Binding;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020007AA RID: 1962
public class GClass932
{
	// Token: 0x0600417B RID: 16763 RVA: 0x001A3374 File Offset: 0x001A1574
	public GClass932(InventoryEquipment equipment, GClass2197 customization)
	{
		this.equipment = equipment;
		this.customization = customization;
		this.onProgress = new BindableEvent();
		this.hash = this.method_0();
		this.progress = 0f;
	}

	// Token: 0x0600417C RID: 16764 RVA: 0x001A33AC File Offset: 0x001A15AC
	public void Progress(float newProgress)
	{
		this.progress = newProgress;
		this.onProgress.Invoke();
	}

	// Token: 0x0600417D RID: 16765 RVA: 0x00370128 File Offset: 0x0036E328
	public int method_0()
	{
		int num = 71;
		num = 4331 + GClass928.GetItemHash(this.equipment);
		foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in this.customization)
		{
			EBodyModelPart ebodyModelPart;
			MongoID mongoID;
			keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
			MongoID mongoID2 = mongoID;
			num = num * 53 + mongoID2.GetHashCode();
		}
		return num;
	}

	// Token: 0x04003502 RID: 13570
	public readonly InventoryEquipment equipment;

	// Token: 0x04003503 RID: 13571
	public readonly GClass2197 customization;

	// Token: 0x04003504 RID: 13572
	public readonly BindableEvent onProgress;

	// Token: 0x04003505 RID: 13573
	public readonly int hash;

	// Token: 0x04003506 RID: 13574
	public float progress;
}
