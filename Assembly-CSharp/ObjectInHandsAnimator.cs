using System;
using System.Collections.Generic;
using AnimationEventSystem;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000600 RID: 1536
public abstract class ObjectInHandsAnimator
{
	// Token: 0x1700084F RID: 2127
	// (get) Token: 0x06003394 RID: 13204 RVA: 0x00198FF9 File Offset: 0x001971F9
	public IAnimator Animator
	{
		get
		{
			return this.AnimatorGetter();
		}
	}

	// Token: 0x17000850 RID: 2128
	// (get) Token: 0x06003395 RID: 13205 RVA: 0x00199006 File Offset: 0x00197206
	public bool IsInInteraction
	{
		get
		{
			return WeaponAnimationSpeedControllerClass.GetBoolUseLeftHand(this.Animator);
		}
	}

	// Token: 0x17000851 RID: 2129
	// (get) Token: 0x06003396 RID: 13206 RVA: 0x00199013 File Offset: 0x00197213
	public bool IsInInventory
	{
		get
		{
			return WeaponAnimationSpeedControllerClass.GetBoolInventory(this.Animator);
		}
	}

	// Token: 0x17000852 RID: 2130
	// (get) Token: 0x06003397 RID: 13207 RVA: 0x00199020 File Offset: 0x00197220
	public bool IsInventoryLocked
	{
		get
		{
			return this.InventoryLocked;
		}
	}

	// Token: 0x17000853 RID: 2131
	// (get) Token: 0x06003398 RID: 13208 RVA: 0x00199028 File Offset: 0x00197228
	public virtual Action FireEventAction
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x0019902B File Offset: 0x0019722B
	public void AnimatorEventHandler(int functionNameHash, AnimationEventParameter parameter)
	{
		GClass756.AnimatorEventHandler(this.EventsConsumers, functionNameHash, parameter);
	}

	// Token: 0x0600339A RID: 13210 RVA: 0x0019903A File Offset: 0x0019723A
	public void Gesture(EInteraction index)
	{
		WeaponAnimationSpeedControllerClass.TriggerGesture(this.Animator);
		WeaponAnimationSpeedControllerClass.SetUseLeftHand(this.Animator, true);
		WeaponAnimationSpeedControllerClass.SetLActionIndex(this.Animator, 0);
		WeaponAnimationSpeedControllerClass.SetGestureIndex(this.Animator, (float)(index - EInteraction.ThereGesture));
	}

	// Token: 0x0600339B RID: 13211 RVA: 0x0019906F File Offset: 0x0019726F
	public void ShowCompass(bool show)
	{
		if (show)
		{
			WeaponAnimationSpeedControllerClass.SetUseLeftHand(this.Animator, true);
		}
		WeaponAnimationSpeedControllerClass.SetLActionIndex(this.Animator, show ? 404 : 0);
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x00199096 File Offset: 0x00197296
	public void ShowRadioTransmitter(bool show)
	{
		if (show)
		{
			WeaponAnimationSpeedControllerClass.SetUseLeftHand(this.Animator, true);
		}
		WeaponAnimationSpeedControllerClass.SetLActionIndex(this.Animator, show ? 404 : 0);
	}

	// Token: 0x0600339D RID: 13213 RVA: 0x001990BD File Offset: 0x001972BD
	public void AddEventsConsumer([NotNull] IActorEvents eventsConsumer)
	{
		this.EventsConsumers.Add(eventsConsumer);
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x001990CB File Offset: 0x001972CB
	public void RemoveEventsConsumer([NotNull] IActorEvents eventsConsumer)
	{
		this.EventsConsumers.Remove(eventsConsumer);
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x0033C3B8 File Offset: 0x0033A5B8
	public virtual void SetAnimatorGetter(Func<IAnimator> getter)
	{
		using (GClass4062.BeginSampleWithToken("ObjectInHandsAnimator:77.SetAnimatorGetter", "SetAnimatorGetter"))
		{
			this.AnimatorGetter = getter;
			this.AnimatorLayersCount = this.Animator.layerCount;
			this.ExistedParameters.Clear();
			for (int i = 0; i < this.Animator.parameterCount; i++)
			{
				AnimatorParameterInfo parameter = this.Animator.GetParameter(i);
				this.ExistedParameters.Add(parameter.nameHash);
			}
		}
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x001990DA File Offset: 0x001972DA
	public bool HasParameter(int parameterHash)
	{
		return this.ExistedParameters.Contains(parameterHash);
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x001990E8 File Offset: 0x001972E8
	public void SetPlayerState(ObjectInHandsAnimator.PlayerState state)
	{
		if (this.HasParameter(WeaponAnimationSpeedControllerClass.INT_PLAYERSTATE))
		{
			WeaponAnimationSpeedControllerClass.SetPlayerState(this.Animator, (int)state);
		}
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x00199103 File Offset: 0x00197303
	public void SetPatrol(bool b)
	{
		WeaponAnimationSpeedControllerClass.SetPatrol(this.Animator, b);
	}

	// Token: 0x060033A3 RID: 13219 RVA: 0x00199111 File Offset: 0x00197311
	public void SkipTime(float t)
	{
		this.Animator.Update(t);
	}

	// Token: 0x060033A4 RID: 13220 RVA: 0x0033C450 File Offset: 0x0033A650
	public bool CurrentStateNameIs(int layer, string sname)
	{
		return this.Animator.GetCurrentAnimatorStateInfo(layer).IsName(sname);
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x0019911F File Offset: 0x0019731F
	public void SetLayerWeight(int layerid, int p2)
	{
		this.Animator.SetLayerWeight(layerid, (float)p2);
	}

	// Token: 0x060033A6 RID: 13222 RVA: 0x0019912F File Offset: 0x0019732F
	public void SetLayerWeight(int layerId, float weight)
	{
		this.Animator.SetLayerWeight(layerId, weight);
	}

	// Token: 0x060033A7 RID: 13223 RVA: 0x0019913E File Offset: 0x0019733E
	public void SetLayerWeight(string layerName, int p2)
	{
		this.Animator.SetLayerWeight(this.Animator.GetLayerIndex(layerName), (float)p2);
	}

	// Token: 0x060033A8 RID: 13224 RVA: 0x00199159 File Offset: 0x00197359
	public void ResetLeftHand()
	{
		WeaponAnimationSpeedControllerClass.SetUseLeftHand(this.Animator, false);
	}

	// Token: 0x060033A9 RID: 13225 RVA: 0x00199167 File Offset: 0x00197367
	public void SetInventory(bool open)
	{
		if (this.InventoryLocked)
		{
			return;
		}
		WeaponAnimationSpeedControllerClass.SetInventory(this.Animator, open);
		this.ResetLeftHand();
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x00199184 File Offset: 0x00197384
	public void LockInventory()
	{
		this.InventoryLocked = true;
	}

	// Token: 0x060033AB RID: 13227 RVA: 0x0019918D File Offset: 0x0019738D
	public void UnlockInventory()
	{
		this.InventoryLocked = false;
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x00199196 File Offset: 0x00197396
	public void SetActiveParam(bool active, bool resetLeftHand = true)
	{
		WeaponAnimationSpeedControllerClass.SetActive(this.Animator, active);
		if (resetLeftHand)
		{
			this.ResetLeftHand();
		}
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x001991AD File Offset: 0x001973AD
	public void SetFastHide(bool fastHide)
	{
		WeaponAnimationSpeedControllerClass.SetFastHide(this.Animator, fastHide);
	}

	// Token: 0x060033AE RID: 13230 RVA: 0x001991BB File Offset: 0x001973BB
	public void SetQuickFire(bool quickFire)
	{
		WeaponAnimationSpeedControllerClass.SetQuickFire(this.Animator, quickFire);
	}

	// Token: 0x060033AF RID: 13231 RVA: 0x001991C9 File Offset: 0x001973C9
	public void SetPointOfViewOnSpawn(EPointOfView pointOfView)
	{
		WeaponAnimationSpeedControllerClass.SetThirdPerson(this.Animator, (float)((pointOfView == EPointOfView.ThirdPerson) ? 1 : 0));
	}

	// Token: 0x060033B0 RID: 13232 RVA: 0x001991DF File Offset: 0x001973DF
	public void SetAnimationSpeed(float speed)
	{
		this.Animator.speed = speed;
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x001991ED File Offset: 0x001973ED
	public void SetLActionIndex(int actionIndex)
	{
		WeaponAnimationSpeedControllerClass.SetLActionIndex(this.Animator, actionIndex);
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x001991FB File Offset: 0x001973FB
	public void SetDeflected(bool b)
	{
		WeaponAnimationSpeedControllerClass.SetDeflected(this.Animator, b ? 1f : 0f);
	}

	// Token: 0x060033B3 RID: 13235 RVA: 0x00199217 File Offset: 0x00197417
	public void SetMeleeSpeed(float speed)
	{
		WeaponAnimationSpeedControllerClass.SetSwingSpeed(this.Animator, speed);
	}

	// Token: 0x060033B4 RID: 13236 RVA: 0x00199225 File Offset: 0x00197425
	public float GetAnimatorParameter(int hash)
	{
		return this.Animator.GetFloat(hash);
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x00199233 File Offset: 0x00197433
	public float GetLeftHandProgress()
	{
		return this.Animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS);
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x00199245 File Offset: 0x00197445
	public float GetLayerWeight(int layerIndex)
	{
		if (layerIndex >= 0 && layerIndex < this.AnimatorLayersCount)
		{
			return this.Animator.GetLayerWeight(layerIndex);
		}
		return 0f;
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x00199266 File Offset: 0x00197466
	public ObjectInHandsAnimator()
	{
	}

	// Token: 0x04002809 RID: 10249
	[NonSerialized]
	public bool InventoryLocked;

	// Token: 0x0400280A RID: 10250
	public const int LACTION_DROP_BACKPACK_INDEX = 300;

	// Token: 0x0400280B RID: 10251
	public const int LACTION_PICKUP_INDEX = 1;

	// Token: 0x0400280C RID: 10252
	[NonSerialized]
	public const string LACTIONS_LAYER_NAME = "LActions";

	// Token: 0x0400280D RID: 10253
	[NonSerialized]
	public Func<IAnimator> AnimatorGetter;

	// Token: 0x0400280E RID: 10254
	[NonSerialized]
	public int AnimatorLayersCount;

	// Token: 0x0400280F RID: 10255
	[NonSerialized]
	public List<IActorEvents> EventsConsumers = new List<IActorEvents>(2);

	// Token: 0x04002810 RID: 10256
	[NonSerialized]
	public HashSet<int> ExistedParameters = new HashSet<int>();

	// Token: 0x04002811 RID: 10257
	public int LACTIONS_LAYER_INDEX = -1;

	// Token: 0x020023C9 RID: 9161
	public enum PlayerState
	{
		// Token: 0x0400D577 RID: 54647
		None,
		// Token: 0x0400D578 RID: 54648
		Idle,
		// Token: 0x0400D579 RID: 54649
		Jump,
		// Token: 0x0400D57A RID: 54650
		Sprint,
		// Token: 0x0400D57B RID: 54651
		Prone
	}
}
