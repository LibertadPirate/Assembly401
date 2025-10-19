using System;
using System.Text;
using AnimationEventSystem;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000E36 RID: 3638
public abstract class GClass1492
{
	// Token: 0x0600710B RID: 28939 RVA: 0x0044B548 File Offset: 0x00449748
	public static string CreateStateSnapshot(Player player)
	{
		StringBuilder stringBuilder = new StringBuilder();
		GClass1492.smethod_0(stringBuilder, player);
		Player.FirearmController firearmController = player.HandsController as Player.FirearmController;
		if (firearmController != null)
		{
			GClass1492.smethod_1(stringBuilder, player.ProfileId, firearmController);
		}
		GClass1492.smethod_3(stringBuilder, player.HandsController);
		GClass1492.smethod_4(stringBuilder, "Hands animator", player.HandsAnimator.Animator);
		GClass1492.smethod_2(stringBuilder, player.MovementContext);
		GClass1492.smethod_4(stringBuilder, "Body animator", player.BodyAnimatorCommon);
		return stringBuilder.ToString();
	}

	// Token: 0x0600710C RID: 28940 RVA: 0x0044B5C4 File Offset: 0x004497C4
	public static void smethod_0(StringBuilder output, Player player)
	{
		GClass1492.smethod_5(output, string.Format("Snapshot of player {0}, IsAI {1}", player.Profile.Nickname, player.IsAI));
		string currentHandsOperationName = (player.HandsController as Player.ItemHandsController).CurrentHandsOperationName;
		output.AppendFormat("HandsOperation: {0}", currentHandsOperationName);
		output.AppendLine();
	}

	// Token: 0x0600710D RID: 28941 RVA: 0x0044B61C File Offset: 0x0044981C
	public static void smethod_1(StringBuilder output, string playerProfileId, Player.FirearmController firearmController)
	{
		Weapon item = firearmController.Item;
		bool flag = item.GetCurrentMagazine() != null;
		GClass1492.smethod_5(output, " ==== Weapon logical state ==== ");
		output.Append(item.ShortName.Localized(null));
		output.AppendLine();
		output.AppendFormat("IsTriggerPressed: {0}", firearmController.IsTriggerPressed);
		output.AppendLine();
		if (flag)
		{
			MagazineItemClass currentMagazine = item.GetCurrentMagazine();
			output.AppendFormat("Mag inserted, ammo: {0}/{1}", currentMagazine.Count, currentMagazine.MaxCount);
			output.AppendLine();
		}
		else
		{
			output.Append("Mag not inserted");
			output.AppendLine();
		}
		if (item.HasChambers)
		{
			for (int i = 0; i < item.Chambers.Length; i++)
			{
				AmmoItemClass ammoItemClass = item.Chambers[i].ContainedItem as AmmoItemClass;
				string arg = (ammoItemClass == null) ? "empty" : ("full (" + ammoItemClass.ShortName.Localized(null) + ")");
				output.AppendFormat("Chamber #{0} is {1}", i, arg);
				output.AppendLine();
			}
		}
		else
		{
			output.AppendLine("No chambers");
			output.AppendLine();
		}
		bool flag2 = item.MalfState.IsKnownMalfunction(playerProfileId);
		output.AppendFormat("Malfunction: {0}, source: {1}, isKnown: {2}", item.MalfState.State, item.MalfState.Source, flag2);
		output.AppendLine();
	}

	// Token: 0x0600710E RID: 28942 RVA: 0x0044B794 File Offset: 0x00449994
	public static void smethod_2(StringBuilder output, MovementContext movementContext)
	{
		GClass1492.smethod_5(output, " ==== Movement Context logical state ==== ");
		output.AppendLine(string.Format("CurrentState: {0} {1}", movementContext.CurrentState.Name, movementContext.CurrentState.Type));
		output.AppendLine();
		output.AppendLine(string.Format("CharacterMovementSpeed: {0}", movementContext.CharacterMovementSpeed));
		output.AppendLine();
		output.AppendLine(string.Format("SmoothedCharacterMovementSpeed: {0}", movementContext.SmoothedCharacterMovementSpeed));
		output.AppendLine();
		output.AppendLine(string.Format("SprintSpeed: {0}", movementContext.SprintSpeed));
		output.AppendLine();
		output.AppendLine(string.Format("IsSprintEnabled: {0}", movementContext.IsSprintEnabled));
		output.AppendLine();
		output.AppendLine(string.Format("StateSpeedLimit: {0}", movementContext.StateSpeedLimit));
		output.AppendLine();
		output.AppendLine(string.Format("StateSprintSpeedLimit: {0}", movementContext.StateSprintSpeedLimit));
		output.AppendLine();
		output.AppendLine(string.Format("MaxSpeed: {0}", movementContext.MaxSpeed));
		output.AppendLine();
	}

	// Token: 0x0600710F RID: 28943 RVA: 0x0044B8DC File Offset: 0x00449ADC
	public static void smethod_3(StringBuilder output, Player.AbstractHandsController firearmController)
	{
		GClass1492.smethod_5(output, " ==== Animation events history ====");
		int num = 0;
		foreach (AnimationEventsSequenceData.GStruct142 gstruct in firearmController.AnimationEventsEmitter.EventsSequenceData.AnimationEventsDebugQueue)
		{
			string animStateByNameHash = GClass758.GetAnimStateByNameHash(gstruct.StateNameShortHash);
			output.AppendFormat("Event #{0}: {1}.{2}, conditionPassed: {3}", new object[]
			{
				num++,
				animStateByNameHash,
				gstruct.EventName,
				gstruct.ConditionPassed
			});
			output.AppendLine();
		}
	}

	// Token: 0x06007110 RID: 28944 RVA: 0x0044B990 File Offset: 0x00449B90
	public static void smethod_4(StringBuilder output, string caption, IAnimator animator)
	{
		GClass1492.smethod_5(output, " ==== " + caption + " ====");
		for (int i = 0; i < animator.layerCount; i++)
		{
			AnimatorStateInfoWrapper currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
			string animStateByNameHash = GClass758.GetAnimStateByNameHash(currentAnimatorStateInfo.shortNameHash);
			output.AppendFormat("Layer #{0} ", i);
			output.AppendFormat("currentState: {0} ({1}), normalizedTime: {2}", animStateByNameHash, currentAnimatorStateInfo.shortNameHash, currentAnimatorStateInfo.normalizedTime);
			if (animator.IsInTransition(i))
			{
				AnimatorStateInfoWrapper nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(i);
				string animStateByNameHash2 = GClass758.GetAnimStateByNameHash(nextAnimatorStateInfo.shortNameHash);
				output.AppendFormat(", nextState: {0} ({1}), normalizedTime: {2}", animStateByNameHash2, nextAnimatorStateInfo.shortNameHash, nextAnimatorStateInfo.normalizedTime);
			}
			output.AppendLine();
		}
		output.AppendLine();
		output.AppendFormat("Parameters", Array.Empty<object>());
		output.AppendLine();
		int j = 0;
		while (j < animator.parameterCount)
		{
			AnimatorParameterInfo parameter = animator.GetParameter(j);
			string text = string.Empty;
			AnimatorControllerParameterType type = parameter.type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
				text = animator.GetFloat(parameter.nameHash).ToString();
				break;
			case (AnimatorControllerParameterType)2:
				break;
			case AnimatorControllerParameterType.Int:
				text = animator.GetInteger(parameter.nameHash).ToString();
				break;
			case AnimatorControllerParameterType.Bool:
				goto IL_155;
			default:
				if (type == AnimatorControllerParameterType.Trigger)
				{
					goto IL_155;
				}
				break;
			}
			IL_16D:
			string text2 = WeaponAnimationSpeedControllerClass.ParameterHashToName(parameter.nameHash);
			output.AppendFormat("{0} = {1}   ({2}, {3})", new object[]
			{
				text2,
				text,
				parameter.nameHash,
				parameter.type
			});
			output.AppendLine();
			j++;
			continue;
			IL_155:
			text = animator.GetBool(parameter.nameHash).ToString();
			goto IL_16D;
		}
	}

	// Token: 0x06007111 RID: 28945 RVA: 0x001C3D2E File Offset: 0x001C1F2E
	public static void smethod_5(StringBuilder output, string caption)
	{
		output.AppendLine();
		output.Append(caption);
		output.AppendLine();
	}
}
