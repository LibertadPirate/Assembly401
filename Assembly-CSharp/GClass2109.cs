using System;
using EFT;
using UnityEngine;

// Token: 0x020012AF RID: 4783
public class GClass2109 : MovementContext
{
	// Token: 0x170016EB RID: 5867
	// (set) Token: 0x0600997D RID: 39293 RVA: 0x001DDD74 File Offset: 0x001DBF74
	public override bool IsInPronePose
	{
		set
		{
			if (this.PlayerAnimator_1.IsProneReload())
			{
				return;
			}
			base.IsInPronePose = value;
		}
	}

	// Token: 0x0600997E RID: 39294 RVA: 0x001DDD8B File Offset: 0x001DBF8B
	public new static GClass2109 Create(Player player, Func<IAnimator> animatorGetter, Func<ICharacterController> characterControllerGetter, LayerMask groundMask)
	{
		return MovementContext.Create<GClass2109>(player, animatorGetter, characterControllerGetter, groundMask);
	}

	// Token: 0x0600997F RID: 39295 RVA: 0x004C93D4 File Offset: 0x004C75D4
	public void DrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(base.TransformPosition, 0.04f);
		Gizmos.color = Color.magenta;
		Gizmos.DrawRay(base.TransformPosition + 1.5f * Vector3.up, Quaternion.Euler(base.Pitch, base.Yaw, 0f) * Vector3.forward);
	}

	// Token: 0x06009980 RID: 39296 RVA: 0x001DDD96 File Offset: 0x001DBF96
	public override void ApplyMotion(Vector3 motion, float deltaTime)
	{
		if (((ClientPlayer)this._player).TranslateNetCommands)
		{
			base.ApplyMotion(motion, deltaTime);
		}
	}
}
