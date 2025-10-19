using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001B1B RID: 6939
public class GClass3492 : GClass3475<GClass3407>, GInterface444, GInterface443, GInterface438
{
	// Token: 0x0600D2C4 RID: 53956 RVA: 0x0056D3D4 File Offset: 0x0056B5D4
	public GClass3492(ushort id, TraderControllerClass controller, GClass3407 plantTripwireResult, Vector3 fromPosition, Vector3 toPosition, IPlayer player) : base(id, controller, plantTripwireResult)
	{
		this.Tripwire = plantTripwireResult.Tripwire;
		this.ItemAddress_0 = this.Tripwire.Parent;
		this.PlantingKitsItemClass = plantTripwireResult.PlantingKit;
		PlantingKitsItemClass plantingKitsItemClass = this.PlantingKitsItemClass;
		this.ItemAddress_1 = ((plantingKitsItemClass != null) ? plantingKitsItemClass.Parent : null);
		this.Vector3_0 = fromPosition;
		this.Vector3_1 = toPosition;
		this.Iplayer_0 = player;
	}

	// Token: 0x17002401 RID: 9217
	// (get) Token: 0x0600D2C5 RID: 53957 RVA: 0x002033BA File Offset: 0x002015BA
	public Item Item1
	{
		get
		{
			return this.Tripwire;
		}
	}

	// Token: 0x17002402 RID: 9218
	// (get) Token: 0x0600D2C6 RID: 53958 RVA: 0x002033C2 File Offset: 0x002015C2
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002403 RID: 9219
	// (get) Token: 0x0600D2C7 RID: 53959 RVA: 0x002033CA File Offset: 0x002015CA
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002404 RID: 9220
	// (get) Token: 0x0600D2C8 RID: 53960 RVA: 0x002033CD File Offset: 0x002015CD
	public Item Item2
	{
		get
		{
			return this.PlantingKitsItemClass;
		}
	}

	// Token: 0x17002405 RID: 9221
	// (get) Token: 0x0600D2C9 RID: 53961 RVA: 0x002033D5 File Offset: 0x002015D5
	public ItemAddress From2
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x17002406 RID: 9222
	// (get) Token: 0x0600D2CA RID: 53962 RVA: 0x002033DD File Offset: 0x002015DD
	public ItemAddress To2
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600D2CB RID: 53963 RVA: 0x0056D444 File Offset: 0x0056B644
	public override BaseDescriptorClass ToDescriptor()
	{
		GClass1976 gclass = new GClass1976();
		gclass.Operation = this;
		gclass.TripwireId = this.Tripwire.Id;
		PlantingKitsItemClass plantingKitsItemClass = this.PlantingKitsItemClass;
		gclass.PlantingKitId = ((plantingKitsItemClass != null) ? plantingKitsItemClass.Id : null);
		gclass.FromPosition = this.Vector3_0;
		gclass.ToPosition = this.Vector3_1;
		return gclass;
	}

	// Token: 0x0600D2CC RID: 53964 RVA: 0x002033E0 File Offset: 0x002015E0
	public override void Dispose()
	{
		base.Dispose();
		if (base.Status == EOperationStatus.Succeeded)
		{
			Singleton<GInterface169>.Instance.PlantTripwire(this.Tripwire, this.Iplayer_0.ProfileId, this.Vector3_0, this.Vector3_1);
		}
	}

	// Token: 0x0600D2CD RID: 53965 RVA: 0x00203418 File Offset: 0x00201618
	public override Task<IResult> ExecuteInternal()
	{
		if (!this.Iplayer_0.IsAI && this.PlantingKitsItemClass == null)
		{
			return Task.FromResult<IResult>(new FailedResult("PlantingKit is not specified", 0));
		}
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D2CE RID: 53966 RVA: 0x0056D4B4 File Offset: 0x0056B6B4
	public override string ToString()
	{
		string format = "{0} removing {1} from {2} and {3} from {4} to nowhere";
		object[] array = new object[5];
		array[0] = base.ToString();
		array[1] = this.Tripwire.ToFullString();
		array[2] = this.ItemAddress_0;
		int num = 3;
		PlantingKitsItemClass plantingKitsItemClass = this.PlantingKitsItemClass;
		array[num] = ((plantingKitsItemClass != null) ? plantingKitsItemClass.ToFullString() : null);
		array[4] = this.ItemAddress_1;
		return string.Format(format, array);
	}

	// Token: 0x0600D2CF RID: 53967 RVA: 0x0020344B File Offset: 0x0020164B
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A2FD RID: 41725
	public readonly ThrowWeapItemClass Tripwire;

	// Token: 0x0400A2FE RID: 41726
	[CanBeNull]
	[NonSerialized]
	public PlantingKitsItemClass PlantingKitsItemClass;

	// Token: 0x0400A2FF RID: 41727
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A300 RID: 41728
	[CanBeNull]
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A301 RID: 41729
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A302 RID: 41730
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A303 RID: 41731
	[NonSerialized]
	public Vector3 Vector3_1;
}
