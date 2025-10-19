using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using EFT.RocketLauncher.Explosion;
using UnityEngine;

// Token: 0x020020FF RID: 8447
public class GClass3980 : GInterface506
{
	// Token: 0x1400045B RID: 1115
	// (add) Token: 0x0601082B RID: 67627 RVA: 0x0062FAEC File Offset: 0x0062DCEC
	// (remove) Token: 0x0601082C RID: 67628 RVA: 0x0062FB24 File Offset: 0x0062DD24
	public event Action OnExplosionCompleatedEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0601082D RID: 67629 RVA: 0x0022BD1A File Offset: 0x00229F1A
	public GClass3980()
	{
		this.Gclass3983_0 = new GClass3983();
		this.Gclass3978_0 = new GClass3978();
		this.Ginterface510_0 = new GClass3987();
		this.Gclass3982_0 = new GClass3982();
	}

	// Token: 0x0601082E RID: 67630 RVA: 0x0062FB5C File Offset: 0x0062DD5C
	public void Initialize(Weapon weapon, IPlayer player, GInterface510 settings, Material material, Gradient thermalGradient)
	{
		this.Ginterface510_0.Initialize(settings);
		this.Gclass3982_0.Initialize(material, settings.VisualSettings, thermalGradient);
		this.Gclass3983_0.Initialize(new Func<float>(this.method_3), new Func<float>(this.method_4), new Func<float>(this.method_5), new Func<ComputableUnitType>(this.method_6));
		this.Gclass3978_0.Initialize(weapon, player, this.Ginterface510_0.ComputableUnitSettings, this.Ginterface510_0.PhysicalSettings.WeightMultipliers);
		this.method_0();
	}

	// Token: 0x0601082F RID: 67631 RVA: 0x0022BD4E File Offset: 0x00229F4E
	public IEnumerator Explode(Vector3 epicenter)
	{
		yield return this.Gclass3983_0.StartPropagation(epicenter);
		yield return this.Gclass3982_0.Execute(this.Gclass3983_0.ComputableUnits, this.Gclass3983_0.RandomInnerGrid, epicenter);
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		yield break;
	}

	// Token: 0x06010830 RID: 67632 RVA: 0x0022BD64 File Offset: 0x00229F64
	public void method_0()
	{
		this.Gclass3983_0.OnColliderDetectedEvent += this.Gclass3978_0.HandleCollider;
		this.Gclass3983_0.CollectionUpdated += this.method_2;
	}

	// Token: 0x06010831 RID: 67633 RVA: 0x0022BD9A File Offset: 0x00229F9A
	public void method_1()
	{
		this.Gclass3983_0.OnColliderDetectedEvent -= this.Gclass3978_0.HandleCollider;
		this.Gclass3983_0.CollectionUpdated -= this.method_2;
	}

	// Token: 0x06010832 RID: 67634 RVA: 0x0022BDD0 File Offset: 0x00229FD0
	public void Dispose()
	{
		this.Gclass3982_0.Dispose();
		this.method_1();
	}

	// Token: 0x06010833 RID: 67635 RVA: 0x0022BDE3 File Offset: 0x00229FE3
	public void method_2(IEnumerable<GStruct455> collection)
	{
		this.Gclass3982_0.DrawEdge(collection);
	}

	// Token: 0x06010834 RID: 67636 RVA: 0x0022BDF1 File Offset: 0x00229FF1
	[CompilerGenerated]
	public float method_3()
	{
		return this.Ginterface510_0.PhysicalSettings.ExplosionRadius;
	}

	// Token: 0x06010835 RID: 67637 RVA: 0x0022BE03 File Offset: 0x0022A003
	[CompilerGenerated]
	public float method_4()
	{
		return this.Ginterface510_0.PhysicalSettings.PropagationSpeed;
	}

	// Token: 0x06010836 RID: 67638 RVA: 0x0022BE15 File Offset: 0x0022A015
	[CompilerGenerated]
	public float method_5()
	{
		return this.Ginterface510_0.ComputableUnitSettings.Size;
	}

	// Token: 0x06010837 RID: 67639 RVA: 0x0022BE27 File Offset: 0x0022A027
	[CompilerGenerated]
	public ComputableUnitType method_6()
	{
		return this.Ginterface510_0.ComputableUnitSettings.Type;
	}

	// Token: 0x0400CB61 RID: 52065
	[NonSerialized]
	public GInterface510 Ginterface510_0;

	// Token: 0x0400CB62 RID: 52066
	[NonSerialized]
	public GClass3982 Gclass3982_0;

	// Token: 0x0400CB63 RID: 52067
	[NonSerialized]
	public GClass3983 Gclass3983_0;

	// Token: 0x0400CB64 RID: 52068
	[NonSerialized]
	public GClass3978 Gclass3978_0;

	// Token: 0x0400CB65 RID: 52069
	[CompilerGenerated]
	private Action action_0;
}
