using System;
using EFT;
using EFT.Interactive;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001794 RID: 6036
public class GClass2962
{
	// Token: 0x0600BE51 RID: 48721 RVA: 0x001F63C1 File Offset: 0x001F45C1
	public void Initialize(ObservedPlayerView observedPlayer)
	{
		this.ObservedPlayerView_0 = observedPlayer;
	}

	// Token: 0x0600BE52 RID: 48722 RVA: 0x001F63CA File Offset: 0x001F45CA
	public void Execute(ICommandMessage command)
	{
		if (command.Type == CommandMessageType.Gesture)
		{
			this.method_0(command as GClass2813);
		}
	}

	// Token: 0x0600BE53 RID: 48723 RVA: 0x00535724 File Offset: 0x00533924
	public void method_0(GClass2813 gestureCommandMessage)
	{
		this.ObservedPlayerView_0.FirearmsAnimator.Gesture(gestureCommandMessage.Gesture);
		if (gestureCommandMessage.Gesture == EInteraction.FriendlyGesture && this.method_1() && Time.time > this.Float_1)
		{
			GamePlayerOwner.MyPlayer.ShowHelloNotification(this.ObservedPlayerView_0.ObservedPlayerController.InfoContainer.NickName);
			this.Float_1 = Time.time + 5f;
		}
	}

	// Token: 0x0600BE54 RID: 48724 RVA: 0x00535798 File Offset: 0x00533998
	public bool method_1()
	{
		if (!this.ObservedPlayerView_0.HealthController.IsAlive)
		{
			return false;
		}
		Player x = null;
		Ray interactionRay = this.ObservedPlayerView_0.InteractionRay;
		RaycastHit raycastHit;
		GameObject gameObject = GameWorld.FindInteractable(interactionRay, out raycastHit);
		Debug.DrawRay(interactionRay.origin, interactionRay.direction, Color.yellow, 1f);
		if (gameObject != null)
		{
			InteractiveProxy interactiveProxy = null;
			InteractableObject interactableObject = gameObject.GetComponentInParent<InteractableObject>();
			if (interactableObject == null)
			{
				interactiveProxy = gameObject.GetComponent<InteractiveProxy>();
				if (interactiveProxy != null && raycastHit.distance < EFTHardSettings.Instance.DOOR_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST)
				{
					interactableObject = interactiveProxy.Link;
				}
			}
			if (interactableObject != null && interactiveProxy == null)
			{
				if (interactableObject.InteractsFromAppropriateDirection(this.ObservedPlayerView_0.LookDirection))
				{
					if (raycastHit.distance <= EFTHardSettings.Instance.LOOT_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST && interactableObject.isActiveAndEnabled)
					{
						if (raycastHit.distance > EFTHardSettings.Instance.DOOR_RAYCAST_DISTANCE + EFTHardSettings.Instance.BEHIND_CAST && interactableObject is Door)
						{
							interactableObject = null;
						}
					}
					else
					{
						interactableObject = null;
					}
				}
				else
				{
					interactableObject = null;
				}
			}
			x = ((interactableObject == null) ? gameObject.GetComponent<Player>() : null);
		}
		return x != null && x == GamePlayerOwner.MyPlayer;
	}

	// Token: 0x040097BD RID: 38845
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x040097BE RID: 38846
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040097BF RID: 38847
	[NonSerialized]
	public float Float_1;
}
