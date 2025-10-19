using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using FastAnimatorSystem;

// Token: 0x02000CF1 RID: 3313
public abstract class GClass1346
{
	// Token: 0x060066C4 RID: 26308 RVA: 0x0042552C File Offset: 0x0042372C
	public static GClass1346.GClass1347 DeserializeToFlat(byte[] data)
	{
		BinaryReader reader = new BinaryReader(new MemoryStream(data));
		GClass1346.GClass1347 gclass = new GClass1346.GClass1347();
		gclass.Deserialize(reader);
		return gclass;
	}

	// Token: 0x060066C5 RID: 26309 RVA: 0x00425554 File Offset: 0x00423754
	public static FastAnimatorControllerClass ConvertFlatToFast(GClass1346.GClass1347 flatFastAnimatorController)
	{
		int hash = flatFastAnimatorController.States[0].Hash;
		GClass1346.Class908 @class = new GClass1346.Class908
		{
			ControllerHashId = hash,
			AnimatorControllerObjectHash = flatFastAnimatorController.UnityAnimatorControllerObjectHash,
			States = new Dictionary<int, GClass1312>(flatFastAnimatorController.States.Count),
			Parameters = new Dictionary<int, SpeedAnimParamClass>(flatFastAnimatorController.Parameters.Count)
		};
		foreach (GClass1346.GClass1348 gclass in flatFastAnimatorController.States)
		{
			if (gclass.TypeName == GClass1346.String_0)
			{
				GClass1312 gclass2 = gclass.smethod_1(@class);
				@class.States.Add(gclass2.Hash, gclass2);
			}
		}
		foreach (GClass1346.GClass1352 flatAnimatorParameter in flatFastAnimatorController.Parameters)
		{
			SpeedAnimParamClass speedAnimParamClass = flatAnimatorParameter.smethod_5(@class);
			@class.Parameters.Add(speedAnimParamClass.NameHash, speedAnimParamClass);
		}
		foreach (GClass1346.GClass1348 gclass3 in flatFastAnimatorController.States)
		{
			if (!(gclass3.TypeName == GClass1346.String_0))
			{
				GClass1312 gclass4 = gclass3.smethod_1(@class);
				@class.States.Add(gclass4.Hash, gclass4);
			}
		}
		foreach (GClass1346.GClass1350 flatAnimatorControllerTransition in flatFastAnimatorController.Transitions)
		{
			flatAnimatorControllerTransition.smethod_0(@class);
		}
		foreach (KeyValuePair<int, GClass1312> keyValuePair in @class.States)
		{
			CurrentStateAbstractClass currentStateAbstractClass = keyValuePair.Value as CurrentStateAbstractClass;
			if (currentStateAbstractClass != null)
			{
				currentStateAbstractClass.SortTransitions();
			}
			GClass1315 gclass5 = keyValuePair.Value as GClass1315;
			if (gclass5 != null)
			{
				gclass5.SortStates();
			}
		}
		@class.FastAnimatorController.RefreshAllStates();
		return @class.FastAnimatorController;
	}

	// Token: 0x060066C6 RID: 26310 RVA: 0x001BCBC8 File Offset: 0x001BADC8
	public static FastAnimatorControllerClass Deserialize(byte[] data)
	{
		return GClass1346.ConvertFlatToFast(GClass1346.DeserializeToFlat(data));
	}

	// Token: 0x060066C7 RID: 26311 RVA: 0x004257B4 File Offset: 0x004239B4
	public static TransitionClass smethod_0(this GClass1346.GClass1350 flatAnimatorControllerTransition, GClass1346.Class908 context)
	{
		if (!context.States.ContainsKey(flatAnimatorControllerTransition.SourceStateId))
		{
			throw new Exception(string.Format("There is no source state with id: {0}, for transition {1}:{2}", flatAnimatorControllerTransition.SourceStateId, flatAnimatorControllerTransition.Name, flatAnimatorControllerTransition.Hash));
		}
		if (!context.States.ContainsKey(flatAnimatorControllerTransition.DestinationStateId))
		{
			throw new Exception(string.Format("There is no destination state with id: {0}, for transition {1}:{2}", flatAnimatorControllerTransition.DestinationStateId, flatAnimatorControllerTransition.Name, flatAnimatorControllerTransition.Hash));
		}
		CurrentStateAbstractClass currentStateAbstractClass = context.States[flatAnimatorControllerTransition.SourceStateId] as CurrentStateAbstractClass;
		CurrentStateAbstractClass destinationState = context.States[flatAnimatorControllerTransition.DestinationStateId] as CurrentStateAbstractClass;
		GClass1345[] array = new GClass1345[flatAnimatorControllerTransition.Conditions.Count];
		for (int i = 0; i < flatAnimatorControllerTransition.Conditions.Count; i++)
		{
			array[i] = flatAnimatorControllerTransition.Conditions[i].smethod_4(context);
		}
		TransitionClass transitionClass = new TransitionClass(flatAnimatorControllerTransition.Name, flatAnimatorControllerTransition.Hash, currentStateAbstractClass, destinationState, flatAnimatorControllerTransition.IsMuted, flatAnimatorControllerTransition.IsSolo, flatAnimatorControllerTransition.IsFixedDuration, flatAnimatorControllerTransition.ExitTime, flatAnimatorControllerTransition.Duration, flatAnimatorControllerTransition.HasExitTime, flatAnimatorControllerTransition.DestinationStateOffset, array, flatAnimatorControllerTransition.InterruptionSource, flatAnimatorControllerTransition.IsOrderedInterruption);
		currentStateAbstractClass.AddTransition(transitionClass);
		return transitionClass;
	}

	// Token: 0x060066C8 RID: 26312 RVA: 0x00425904 File Offset: 0x00423B04
	public static GClass1312 smethod_1(this GClass1346.GClass1348 controllerEntity, GClass1346.Class908 context)
	{
		string typeName = controllerEntity.TypeName;
		if (typeName == GClass1346.String_0)
		{
			string animatorControllerObjectHash = context.AnimatorControllerObjectHash;
			return new FastAnimatorControllerClass(controllerEntity.Name, controllerEntity.Hash, animatorControllerObjectHash);
		}
		if (typeName == GClass1346.String_1)
		{
			GClass1316 gclass = new GClass1316(controllerEntity.Name, controllerEntity.Hash, controllerEntity.DefaultStateHash)
			{
				LayerWeight = controllerEntity.LayerWeight,
				Gclass1328_0 = GClass1346.smethod_2(controllerEntity.Behaviors)
			};
			(context.States[controllerEntity.ParentStateMachine] as FastAnimatorControllerClass).AddLayer(gclass);
			return gclass;
		}
		if (typeName == GClass1346.String_2)
		{
			GClass1317 gclass2 = new GClass1317(controllerEntity.Name, controllerEntity.Hash, controllerEntity.DefaultStateHash)
			{
				Gclass1328_0 = GClass1346.smethod_2(controllerEntity.Behaviors)
			};
			(context.States[controllerEntity.ParentStateMachine] as GClass1315).AddStateMachine(gclass2);
			return gclass2;
		}
		SpeedAnimParamClass speedAnimParam = null;
		context.Parameters.TryGetValue(controllerEntity.SpeedMultiplierParameterHash, out speedAnimParam);
		if (typeName == GClass1346.String_3)
		{
			GClass1326 clipInfo = controllerEntity.Motions[0].smethod_3();
			GClass1322 gclass3 = new GClass1322(controllerEntity.Name, controllerEntity.Hash, controllerEntity.SpeedMultiplier, speedAnimParam, clipInfo)
			{
				Gclass1328_0 = GClass1346.smethod_2(controllerEntity.Behaviors)
			};
			(context.States[controllerEntity.ParentStateMachine] as GClass1315).AddState(gclass3);
			return gclass3;
		}
		if (typeName == GClass1346.String_4)
		{
			List<GClass1346.GClass1349> motions = controllerEntity.Motions;
			List<GClass1326> list = new List<GClass1326>((motions != null) ? motions.Count : 0);
			if (controllerEntity.Motions != null)
			{
				for (int i = 0; i < controllerEntity.Motions.Count; i++)
				{
					list.Add(controllerEntity.Motions[i].smethod_3());
				}
			}
			MoveAllOperationClass moveAllOperationClass = new MoveAllOperationClass(controllerEntity.Name, controllerEntity.Hash, controllerEntity.SpeedMultiplier, speedAnimParam, list)
			{
				Gclass1328_0 = GClass1346.smethod_2(controllerEntity.Behaviors)
			};
			(context.States[controllerEntity.ParentStateMachine] as GClass1315).AddState(moveAllOperationClass);
			return moveAllOperationClass;
		}
		throw new NotImplementedException(typeName);
	}

	// Token: 0x060066C9 RID: 26313 RVA: 0x00425B30 File Offset: 0x00423D30
	public static GClass1328[] smethod_2(GClass1328[] behaviors)
	{
		GClass1328[] array = new GClass1328[behaviors.Length];
		for (int i = 0; i < behaviors.Length; i++)
		{
			array[i] = behaviors[i].Clone();
		}
		return array;
	}

	// Token: 0x060066CA RID: 26314 RVA: 0x001BCBD5 File Offset: 0x001BADD5
	public static GClass1326 smethod_3(this GClass1346.GClass1349 motion)
	{
		return GClass1327.Create(motion.Duration, motion.Name, motion.IsLooping, motion.ClipInstanceId);
	}

	// Token: 0x060066CB RID: 26315 RVA: 0x00425B60 File Offset: 0x00423D60
	public static GClass1345 smethod_4(this GClass1346.GClass1351 flatTranstionCondition, GClass1346.Class908 context)
	{
		SpeedAnimParamClass speedAnimParamClass = context.Parameters[flatTranstionCondition.ParameterNameHash];
		ThresholdClass thresholdClass = new ThresholdClass(speedAnimParamClass.ValueType);
		thresholdClass.SetValue(flatTranstionCondition.ThresholdValue);
		return new GClass1345(speedAnimParamClass, thresholdClass, flatTranstionCondition.ConditionMode);
	}

	// Token: 0x060066CC RID: 26316 RVA: 0x00425BA4 File Offset: 0x00423DA4
	public static SpeedAnimParamClass smethod_5(this GClass1346.GClass1352 flatAnimatorParameter, GClass1346.Class908 context)
	{
		SpeedAnimParamClass speedAnimParamClass = new SpeedAnimParamClass(flatAnimatorParameter.Name, flatAnimatorParameter.Type, flatAnimatorParameter.Hash, flatAnimatorParameter.IsControlledByAnimationCurver, flatAnimatorParameter.DefaultFloatValue, flatAnimatorParameter.DefaultIntValue, flatAnimatorParameter.DefaultBoolValue);
		speedAnimParamClass.SetValue(flatAnimatorParameter.Value);
		context.FastAnimatorController.AddParameter(speedAnimParamClass);
		return speedAnimParamClass;
	}

	// Token: 0x060066CD RID: 26317 RVA: 0x00425BFC File Offset: 0x00423DFC
	public static MemoryStream Serialize(FastAnimatorControllerClass fastAnimatorController)
	{
		GClass1346.GClass1347 gclass = new GClass1346.GClass1347();
		List<GClass1346.GClass1348> list = new List<GClass1346.GClass1348>
		{
			fastAnimatorController.smethod_15()
		};
		list.AddRange(fastAnimatorController.smethod_6());
		gclass.UnityAnimatorControllerObjectHash = fastAnimatorController.UnityAnimatorControllerObjectHash;
		gclass.Parameters = fastAnimatorController.smethod_8();
		gclass.States = list;
		gclass.Transitions = fastAnimatorController.smethod_7();
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(memoryStream);
		gclass.Serialize(writer);
		return memoryStream;
	}

	// Token: 0x060066CE RID: 26318 RVA: 0x00425C6C File Offset: 0x00423E6C
	public static List<GClass1346.GClass1348> smethod_6(this FastAnimatorControllerClass fastAnimatorController)
	{
		List<GClass1346.GClass1348> list = new List<GClass1346.GClass1348>();
		for (int i = 0; i < fastAnimatorController.LayersCount; i++)
		{
			GClass1316 layerStateMachine = fastAnimatorController.GetLayerStateMachine(i);
			list.AddRange(layerStateMachine.smethod_10());
		}
		return list;
	}

	// Token: 0x060066CF RID: 26319 RVA: 0x00425CA8 File Offset: 0x00423EA8
	public static List<GClass1346.GClass1350> smethod_7(this FastAnimatorControllerClass fastAnimatorController)
	{
		List<GClass1346.GClass1350> list = new List<GClass1346.GClass1350>();
		Queue<GClass1315> queue = new Queue<GClass1315>();
		for (int i = 0; i < fastAnimatorController.LayersCount; i++)
		{
			GClass1316 layerStateMachine = fastAnimatorController.GetLayerStateMachine(i);
			queue.Enqueue(layerStateMachine);
			while (queue.Count > 0)
			{
				GClass1315 gclass = queue.Dequeue();
				list.AddRange(gclass.GetStatesEnumerator().SelectMany(new Func<CurrentStateAbstractClass, IEnumerable<GClass1346.GClass1350>>(GClass1346.Class909.class909_0.method_0)));
				foreach (GClass1315 item in gclass.GetStateMachinesEnumerator())
				{
					queue.Enqueue(item);
				}
			}
		}
		return list;
	}

	// Token: 0x060066D0 RID: 26320 RVA: 0x001BCBF4 File Offset: 0x001BADF4
	public static List<GClass1346.GClass1352> smethod_8(this FastAnimatorControllerClass fastAnimatorController)
	{
		return fastAnimatorController.GetParameters().Select(new Func<SpeedAnimParamClass, GClass1346.GClass1352>(GClass1346.Class909.class909_0.method_2)).ToList<GClass1346.GClass1352>();
	}

	// Token: 0x060066D1 RID: 26321 RVA: 0x00425D78 File Offset: 0x00423F78
	public static GClass1346.GClass1352 smethod_9(this SpeedAnimParamClass animatorParameter)
	{
		return new GClass1346.GClass1352
		{
			Name = animatorParameter.Name,
			Hash = animatorParameter.NameHash,
			Type = animatorParameter.ValueType,
			Value = animatorParameter.GetStringValue(),
			IsControlledByAnimationCurver = animatorParameter.IsControlledByAnimationCurve,
			DefaultBoolValue = animatorParameter.DefaultBoolValue,
			DefaultFloatValue = animatorParameter.DefaultFloatValue,
			DefaultIntValue = animatorParameter.DefaultIntValue
		};
	}

	// Token: 0x060066D2 RID: 26322 RVA: 0x00425DEC File Offset: 0x00423FEC
	public static List<GClass1346.GClass1348> smethod_10(this GClass1316 layerStateMachine)
	{
		List<GClass1346.GClass1348> list = new List<GClass1346.GClass1348>();
		Queue<GClass1315> queue = new Queue<GClass1315>();
		queue.Enqueue(layerStateMachine);
		while (queue.Count > 0)
		{
			GClass1315 gclass = queue.Dequeue();
			list.Add(gclass.smethod_11());
			for (int i = 0; i < gclass.StatesCount; i++)
			{
				CurrentStateAbstractClass state = gclass.GetState(i);
				list.Add(state.smethod_12());
			}
			for (int j = 0; j < gclass.StatesMachinesCount; j++)
			{
				queue.Enqueue(gclass.GetStateMachine(j));
			}
		}
		return list;
	}

	// Token: 0x060066D3 RID: 26323 RVA: 0x00425E78 File Offset: 0x00424078
	public static GClass1346.GClass1348 smethod_11(this GClass1315 layerStateMachine)
	{
		GClass1346.GClass1348 gclass = new GClass1346.GClass1348
		{
			Name = layerStateMachine.Name,
			Hash = layerStateMachine.Hash,
			TypeName = layerStateMachine.GetType().Name,
			ParentStateMachine = layerStateMachine.ParentStateMachine.Hash,
			DefaultStateHash = layerStateMachine.DefaultStateHash,
			Behaviors = layerStateMachine.Gclass1328_0
		};
		GClass1316 gclass2 = layerStateMachine as GClass1316;
		if (gclass2 != null)
		{
			gclass.LayerWeight = gclass2.LayerWeight;
		}
		return gclass;
	}

	// Token: 0x060066D4 RID: 26324 RVA: 0x00425EF4 File Offset: 0x004240F4
	public static GClass1346.GClass1348 smethod_12(this CurrentStateAbstractClass controllerState)
	{
		if (controllerState is GClass1322)
		{
			return ((GClass1322)controllerState).smethod_13();
		}
		if (!(controllerState is MoveAllOperationClass))
		{
			throw new NotImplementedException("Unknown state: " + ((controllerState != null) ? controllerState.ToString() : null));
		}
		return ((MoveAllOperationClass)controllerState).smethod_14();
	}

	// Token: 0x060066D5 RID: 26325 RVA: 0x00425F48 File Offset: 0x00424148
	public static GClass1346.GClass1348 smethod_13(this GClass1322 controllerState)
	{
		return new GClass1346.GClass1348
		{
			Name = controllerState.Name,
			Hash = controllerState.Hash,
			TypeName = controllerState.GetType().Name,
			SpeedMultiplier = controllerState.Float_0,
			SpeedMultiplierParameterHash = ((controllerState.SpeedAnimParamClass != null) ? controllerState.SpeedAnimParamClass.NameHash : 0),
			ParentStateMachine = controllerState.ParentStateMachine.Hash,
			Motions = new List<GClass1346.GClass1349>
			{
				controllerState.ClipInfo.smethod_18()
			},
			Behaviors = controllerState.Gclass1328_0
		};
	}

	// Token: 0x060066D6 RID: 26326 RVA: 0x00425FE4 File Offset: 0x004241E4
	public static GClass1346.GClass1348 smethod_14(this MoveAllOperationClass controllerState)
	{
		GClass1346.GClass1348 gclass = new GClass1346.GClass1348();
		gclass.Name = controllerState.Name;
		gclass.Hash = controllerState.Hash;
		gclass.TypeName = controllerState.GetType().Name;
		gclass.SpeedMultiplier = controllerState.Float_0;
		gclass.SpeedMultiplierParameterHash = ((controllerState.SpeedAnimParamClass != null) ? controllerState.SpeedAnimParamClass.NameHash : 0);
		gclass.ParentStateMachine = controllerState.ParentStateMachine.Hash;
		gclass.Motions = controllerState.BlendSettings.Select(new Func<GClass1326, GClass1346.GClass1349>(GClass1346.Class909.class909_0.method_3)).ToList<GClass1346.GClass1349>();
		gclass.Behaviors = controllerState.Gclass1328_0;
		return gclass;
	}

	// Token: 0x060066D7 RID: 26327 RVA: 0x001BCC25 File Offset: 0x001BAE25
	public static GClass1346.GClass1348 smethod_15(this GClass1312 fastAnimatorController)
	{
		return new GClass1346.GClass1348
		{
			Name = fastAnimatorController.Name,
			Hash = fastAnimatorController.Hash,
			TypeName = fastAnimatorController.GetType().Name,
			Behaviors = fastAnimatorController.Gclass1328_0
		};
	}

	// Token: 0x060066D8 RID: 26328 RVA: 0x0042609C File Offset: 0x0042429C
	public static GClass1346.GClass1350 smethod_16(this TransitionClass transition)
	{
		GClass1346.GClass1350 gclass = new GClass1346.GClass1350();
		gclass.Name = transition.Name;
		gclass.Hash = transition.Hash;
		gclass.SourceStateId = transition.SourceState.Hash;
		gclass.DestinationStateId = transition.DestinationState.Hash;
		gclass.IsMuted = transition.IsMuted;
		gclass.IsSolo = transition.IsSolo;
		gclass.IsFixedDuration = transition.IsFixedDuration;
		gclass.Duration = transition.Duration;
		gclass.ExitTime = transition.ExitTimeNormalized;
		gclass.HasExitTime = transition.HasExitTime;
		gclass.DestinationStateOffset = transition.NormalizedDestinationStateOffset;
		gclass.Conditions = transition.Conditions.Select(new Func<GClass1345, GClass1346.GClass1351>(GClass1346.Class909.class909_0.method_4)).ToList<GClass1346.GClass1351>();
		gclass.InterruptionSource = transition.InterruptionSource;
		gclass.IsOrderedInterruption = transition.IsOrderedInterruption;
		return gclass;
	}

	// Token: 0x060066D9 RID: 26329 RVA: 0x0042618C File Offset: 0x0042438C
	public static GClass1346.GClass1351 smethod_17(this GClass1345 condition)
	{
		return new GClass1346.GClass1351
		{
			ParameterName = condition.Parameter.Name,
			ParameterNameHash = condition.Parameter.NameHash,
			ConditionMode = condition.ConditionMode,
			ThresholdValue = condition.Threshold.GetStringValue()
		};
	}

	// Token: 0x060066DA RID: 26330 RVA: 0x004261E0 File Offset: 0x004243E0
	public static GClass1346.GClass1349 smethod_18(this GClass1326 abstractMotion)
	{
		GClass1327 gclass = abstractMotion as GClass1327;
		if (gclass != null)
		{
			return new GClass1346.GClass1349
			{
				Name = gclass.Name,
				Duration = gclass.Duration,
				IsLooping = gclass.IsLooping,
				ClipInstanceId = gclass.ClipInstanceId
			};
		}
		return new GClass1346.GClass1349
		{
			Name = abstractMotion.Name,
			Duration = abstractMotion.Duration
		};
	}

	// Token: 0x04005A45 RID: 23109
	[NonSerialized]
	public static string String_0 = "FastAnimatorController";

	// Token: 0x04005A46 RID: 23110
	[NonSerialized]
	public static string String_1 = "LayerStateMachine";

	// Token: 0x04005A47 RID: 23111
	[NonSerialized]
	public static string String_2 = "StateMachine";

	// Token: 0x04005A48 RID: 23112
	[NonSerialized]
	public static string String_3 = "AnimatedState";

	// Token: 0x04005A49 RID: 23113
	[NonSerialized]
	public static string String_4 = "OneDBlendTreeState";

	// Token: 0x0200276B RID: 10091
	public class Class908
	{
		// Token: 0x17002E60 RID: 11872
		// (get) Token: 0x06011C52 RID: 72786 RVA: 0x00238E1F File Offset: 0x0023701F
		public FastAnimatorControllerClass FastAnimatorController
		{
			get
			{
				return this.States[this.ControllerHashId] as FastAnimatorControllerClass;
			}
		}

		// Token: 0x0400E4A6 RID: 58534
		public int ControllerHashId;

		// Token: 0x0400E4A7 RID: 58535
		public Dictionary<int, GClass1312> States;

		// Token: 0x0400E4A8 RID: 58536
		public Dictionary<int, SpeedAnimParamClass> Parameters;

		// Token: 0x0400E4A9 RID: 58537
		public string AnimatorControllerObjectHash;
	}

	// Token: 0x0200276C RID: 10092
	public class GClass1347 : ICloneable
	{
		// Token: 0x06011C54 RID: 72788 RVA: 0x00671E38 File Offset: 0x00670038
		public object Clone()
		{
			GClass1346.GClass1347 gclass = new GClass1346.GClass1347();
			gclass.UnityAnimatorControllerObjectHash = this.UnityAnimatorControllerObjectHash;
			gclass.Parameters = new List<GClass1346.GClass1352>(this.Parameters.Count);
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				gclass.Parameters.Add(this.Parameters[i].Clone() as GClass1346.GClass1352);
			}
			gclass.States = new List<GClass1346.GClass1348>(this.States.Count);
			for (int j = 0; j < this.States.Count; j++)
			{
				gclass.States.Add(this.States[j].Clone() as GClass1346.GClass1348);
			}
			gclass.Transitions = new List<GClass1346.GClass1350>(this.Transitions.Count);
			for (int k = 0; k < this.Transitions.Count; k++)
			{
				gclass.Transitions.Add(this.Transitions[k].Clone() as GClass1346.GClass1350);
			}
			return gclass;
		}

		// Token: 0x06011C55 RID: 72789 RVA: 0x00671F40 File Offset: 0x00670140
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.UnityAnimatorControllerObjectHash);
			writer.Write((short)this.Parameters.Count);
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				this.Parameters[i].Serialize(writer);
			}
			writer.Write((short)this.States.Count);
			for (int j = 0; j < this.States.Count; j++)
			{
				this.States[j].Serialize(writer);
			}
			writer.Write((short)this.Transitions.Count);
			for (int k = 0; k < this.Transitions.Count; k++)
			{
				this.Transitions[k].Serialize(writer);
			}
		}

		// Token: 0x06011C56 RID: 72790 RVA: 0x00672008 File Offset: 0x00670208
		public void Deserialize(BinaryReader reader)
		{
			this.UnityAnimatorControllerObjectHash = reader.ReadString();
			short num = reader.ReadInt16();
			this.Parameters = new List<GClass1346.GClass1352>((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				GClass1346.GClass1352 gclass = new GClass1346.GClass1352();
				gclass.Deserialize(reader);
				this.Parameters.Add(gclass);
			}
			short num2 = reader.ReadInt16();
			this.States = new List<GClass1346.GClass1348>((int)num2);
			for (int j = 0; j < (int)num2; j++)
			{
				GClass1346.GClass1348 gclass2 = new GClass1346.GClass1348();
				gclass2.Deserialize(reader);
				this.States.Add(gclass2);
			}
			short num3 = reader.ReadInt16();
			this.Transitions = new List<GClass1346.GClass1350>((int)num3);
			for (int k = 0; k < (int)num3; k++)
			{
				GClass1346.GClass1350 gclass3 = new GClass1346.GClass1350();
				gclass3.Deserialize(reader);
				this.Transitions.Add(gclass3);
			}
		}

		// Token: 0x06011C57 RID: 72791 RVA: 0x00238E3F File Offset: 0x0023703F
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1347)obj)));
		}

		// Token: 0x06011C58 RID: 72792 RVA: 0x006720DC File Offset: 0x006702DC
		public override int GetHashCode()
		{
			return ((this.UnityAnimatorControllerObjectHash.GetHashCode() * 397 ^ this.Parameters.GetHashCode()) * 397 ^ this.States.GetHashCode()) * 397 ^ this.Transitions.GetHashCode();
		}

		// Token: 0x06011C59 RID: 72793 RVA: 0x0067212C File Offset: 0x0067032C
		public bool method_0(GClass1346.GClass1347 other)
		{
			return this.Parameters == null == (other.Parameters == null) && (this.Parameters == null || this.Parameters.SequenceEqual(other.Parameters)) && this.States == null == (other.States == null) && (this.States == null || this.States.SequenceEqual(other.States)) && this.Transitions == null == (other.Transitions == null) && (this.Transitions == null || this.Transitions.SequenceEqual(other.Transitions)) && this.UnityAnimatorControllerObjectHash == other.UnityAnimatorControllerObjectHash;
		}

		// Token: 0x0400E4AA RID: 58538
		public string UnityAnimatorControllerObjectHash;

		// Token: 0x0400E4AB RID: 58539
		public List<GClass1346.GClass1352> Parameters;

		// Token: 0x0400E4AC RID: 58540
		public List<GClass1346.GClass1348> States;

		// Token: 0x0400E4AD RID: 58541
		public List<GClass1346.GClass1350> Transitions;
	}

	// Token: 0x0200276D RID: 10093
	public class GClass1348 : ICloneable
	{
		// Token: 0x06011C5B RID: 72795 RVA: 0x006721E4 File Offset: 0x006703E4
		public object Clone()
		{
			GClass1346.GClass1348 gclass = new GClass1346.GClass1348();
			gclass.TypeName = this.TypeName;
			gclass.Hash = this.Hash;
			gclass.Name = this.Name;
			gclass.ParentStateMachine = this.ParentStateMachine;
			if (this.Motions != null)
			{
				gclass.Motions = new List<GClass1346.GClass1349>(this.Motions.Count);
				for (int i = 0; i < this.Motions.Count; i++)
				{
					gclass.Motions.Add(this.Motions[i].Clone() as GClass1346.GClass1349);
				}
			}
			gclass.SpeedMultiplier = this.SpeedMultiplier;
			gclass.SpeedMultiplierParameterHash = this.SpeedMultiplierParameterHash;
			gclass.LayerWeight = this.LayerWeight;
			gclass.DefaultStateHash = this.DefaultStateHash;
			if (this.Behaviors != null)
			{
				gclass.Behaviors = new GClass1328[this.Behaviors.Length];
				for (int j = 0; j < this.Behaviors.Length; j++)
				{
					gclass.Behaviors[j] = this.Behaviors[j].Clone();
				}
			}
			return gclass;
		}

		// Token: 0x06011C5C RID: 72796 RVA: 0x006722F0 File Offset: 0x006704F0
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.TypeName);
			writer.Write(this.Hash);
			writer.Write(this.Name);
			writer.Write(this.ParentStateMachine);
			if (this.Motions == null)
			{
				writer.Write(0);
			}
			else
			{
				writer.Write((short)this.Motions.Count);
				for (int i = 0; i < this.Motions.Count; i++)
				{
					this.Motions[i].Serialize(writer);
				}
			}
			writer.Write(this.SpeedMultiplier);
			writer.Write(this.SpeedMultiplierParameterHash);
			writer.Write(this.LayerWeight);
			writer.Write(this.DefaultStateHash);
			if (this.Behaviors == null)
			{
				writer.Write(0);
				return;
			}
			writer.Write((short)this.Behaviors.Length);
			for (int j = 0; j < this.Behaviors.Length; j++)
			{
				GClass1328 gclass = this.Behaviors[j];
				if (gclass is GClass1330)
				{
					writer.Write(1);
				}
				else if (gclass is GClass1331)
				{
					writer.Write(2);
				}
				else
				{
					writer.Write(0);
				}
				gclass.Serialize(writer);
			}
		}

		// Token: 0x06011C5D RID: 72797 RVA: 0x00672414 File Offset: 0x00670614
		public void Deserialize(BinaryReader reader)
		{
			this.TypeName = reader.ReadString();
			this.Hash = reader.ReadInt32();
			this.Name = reader.ReadString();
			this.ParentStateMachine = reader.ReadInt32();
			short num = reader.ReadInt16();
			if (num == 0)
			{
				this.Motions = null;
			}
			else
			{
				this.Motions = new List<GClass1346.GClass1349>((int)num);
				for (int i = 0; i < (int)num; i++)
				{
					GClass1346.GClass1349 gclass = new GClass1346.GClass1349();
					gclass.Deserialize(reader);
					this.Motions.Add(gclass);
				}
			}
			this.SpeedMultiplier = reader.ReadSingle();
			this.SpeedMultiplierParameterHash = reader.ReadInt32();
			this.LayerWeight = reader.ReadSingle();
			this.DefaultStateHash = reader.ReadInt32();
			short num2 = reader.ReadInt16();
			if (num2 == 0)
			{
				this.Behaviors = new GClass1328[0];
				return;
			}
			this.Behaviors = new GClass1328[(int)num2];
			for (int j = 0; j < (int)num2; j++)
			{
				switch (reader.ReadInt16())
				{
				case 0:
					throw new NotImplementedException("Failed to deserialize FastBehaviour");
				case 1:
					this.Behaviors[j] = new GClass1330();
					break;
				case 2:
					this.Behaviors[j] = new GClass1331();
					break;
				}
				this.Behaviors[j].Deserialize(reader);
			}
		}

		// Token: 0x06011C5E RID: 72798 RVA: 0x00238E75 File Offset: 0x00237075
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1348)obj)));
		}

		// Token: 0x06011C5F RID: 72799 RVA: 0x00672550 File Offset: 0x00670750
		public override int GetHashCode()
		{
			return ((((((((((this.TypeName != null) ? this.TypeName.GetHashCode() : 0) * 397 ^ this.Hash) * 397 ^ ((this.Name != null) ? this.Name.GetHashCode() : 0)) * 397 ^ this.ParentStateMachine) * 397 ^ ((this.Motions != null) ? this.Motions.GetHashCode() : 0)) * 397 ^ this.SpeedMultiplier.GetHashCode()) * 397 ^ this.SpeedMultiplierParameterHash) * 397 ^ this.LayerWeight.GetHashCode()) * 397 ^ this.DefaultStateHash) * 397 ^ ((this.Behaviors != null) ? this.Behaviors.GetHashCode() : 0);
		}

		// Token: 0x06011C60 RID: 72800 RVA: 0x00672624 File Offset: 0x00670824
		public bool method_0(GClass1346.GClass1348 other)
		{
			return this.Motions == null == (other.Motions == null) && (this.Motions == null || this.Motions.SequenceEqual(other.Motions)) && this.Behaviors == null == (other.Behaviors == null) && (this.Behaviors == null || this.Behaviors.SequenceEqual(other.Behaviors)) && (this.TypeName == other.TypeName && this.Hash == other.Hash && this.Name == other.Name && this.ParentStateMachine == other.ParentStateMachine && this.SpeedMultiplier.Equals(other.SpeedMultiplier) && this.SpeedMultiplierParameterHash == other.SpeedMultiplierParameterHash && this.LayerWeight.Equals(other.LayerWeight)) && this.DefaultStateHash == other.DefaultStateHash;
		}

		// Token: 0x0400E4AE RID: 58542
		public string TypeName;

		// Token: 0x0400E4AF RID: 58543
		public int Hash;

		// Token: 0x0400E4B0 RID: 58544
		public string Name;

		// Token: 0x0400E4B1 RID: 58545
		public int ParentStateMachine;

		// Token: 0x0400E4B2 RID: 58546
		public List<GClass1346.GClass1349> Motions;

		// Token: 0x0400E4B3 RID: 58547
		public float SpeedMultiplier;

		// Token: 0x0400E4B4 RID: 58548
		public int SpeedMultiplierParameterHash;

		// Token: 0x0400E4B5 RID: 58549
		public float LayerWeight;

		// Token: 0x0400E4B6 RID: 58550
		public int DefaultStateHash;

		// Token: 0x0400E4B7 RID: 58551
		public GClass1328[] Behaviors;

		// Token: 0x02003962 RID: 14690
		public enum BehType
		{
			// Token: 0x04012749 RID: 75593
			None,
			// Token: 0x0401274A RID: 75594
			EventsState,
			// Token: 0x0401274B RID: 75595
			PlayerContainer
		}
	}

	// Token: 0x0200276E RID: 10094
	public class GClass1349 : ICloneable
	{
		// Token: 0x06011C62 RID: 72802 RVA: 0x00238EAB File Offset: 0x002370AB
		public object Clone()
		{
			return new GClass1346.GClass1349
			{
				Duration = this.Duration,
				Name = this.Name,
				IsLooping = this.IsLooping,
				ClipInstanceId = this.ClipInstanceId
			};
		}

		// Token: 0x06011C63 RID: 72803 RVA: 0x00238EE2 File Offset: 0x002370E2
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.Duration);
			writer.Write(this.Name);
			writer.Write(this.IsLooping);
			writer.Write(this.ClipInstanceId);
		}

		// Token: 0x06011C64 RID: 72804 RVA: 0x00238F14 File Offset: 0x00237114
		public void Deserialize(BinaryReader reader)
		{
			this.Duration = reader.ReadSingle();
			this.Name = reader.ReadString();
			this.IsLooping = reader.ReadBoolean();
			this.ClipInstanceId = reader.ReadInt32();
		}

		// Token: 0x06011C65 RID: 72805 RVA: 0x00238F46 File Offset: 0x00237146
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1349)obj)));
		}

		// Token: 0x06011C66 RID: 72806 RVA: 0x00672720 File Offset: 0x00670920
		public override int GetHashCode()
		{
			return ((this.Duration.GetHashCode() * 397 ^ ((this.Name != null) ? this.Name.GetHashCode() : 0)) * 397 ^ this.IsLooping.GetHashCode()) * 397 ^ this.ClipInstanceId;
		}

		// Token: 0x06011C67 RID: 72807 RVA: 0x00672774 File Offset: 0x00670974
		public bool method_0(GClass1346.GClass1349 other)
		{
			return this.Duration.Equals(other.Duration) && this.Name == other.Name && this.IsLooping == other.IsLooping && this.ClipInstanceId == other.ClipInstanceId;
		}

		// Token: 0x0400E4B8 RID: 58552
		public float Duration;

		// Token: 0x0400E4B9 RID: 58553
		public string Name;

		// Token: 0x0400E4BA RID: 58554
		public bool IsLooping;

		// Token: 0x0400E4BB RID: 58555
		public int ClipInstanceId;
	}

	// Token: 0x0200276F RID: 10095
	public class GClass1350 : ICloneable
	{
		// Token: 0x06011C69 RID: 72809 RVA: 0x006727C8 File Offset: 0x006709C8
		public object Clone()
		{
			GClass1346.GClass1350 gclass = new GClass1346.GClass1350();
			gclass.Name = this.Name;
			gclass.Hash = this.Hash;
			gclass.SourceStateId = this.SourceStateId;
			gclass.DestinationStateId = this.DestinationStateId;
			gclass.IsMuted = this.IsMuted;
			gclass.IsSolo = this.IsSolo;
			gclass.ExitTime = this.ExitTime;
			gclass.Duration = this.Duration;
			gclass.HasExitTime = this.HasExitTime;
			gclass.DestinationStateOffset = this.DestinationStateOffset;
			gclass.InterruptionSource = this.InterruptionSource;
			gclass.IsOrderedInterruption = this.IsOrderedInterruption;
			gclass.Conditions = new List<GClass1346.GClass1351>(this.Conditions.Count);
			for (int i = 0; i < this.Conditions.Count; i++)
			{
				gclass.Conditions.Add(this.Conditions[i].Clone() as GClass1346.GClass1351);
			}
			return gclass;
		}

		// Token: 0x06011C6A RID: 72810 RVA: 0x006728BC File Offset: 0x00670ABC
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.Name);
			writer.Write(this.Hash);
			writer.Write(this.SourceStateId);
			writer.Write(this.DestinationStateId);
			writer.Write(this.IsMuted);
			writer.Write(this.IsSolo);
			writer.Write(this.ExitTime);
			writer.Write(this.Duration);
			writer.Write(this.HasExitTime);
			writer.Write(this.DestinationStateOffset);
			writer.Write((short)this.InterruptionSource);
			writer.Write(this.IsOrderedInterruption);
			if (this.Conditions == null)
			{
				writer.Write(0);
				return;
			}
			writer.Write((short)this.Conditions.Count);
			for (int i = 0; i < this.Conditions.Count; i++)
			{
				this.Conditions[i].Serialize(writer);
			}
		}

		// Token: 0x06011C6B RID: 72811 RVA: 0x006729A4 File Offset: 0x00670BA4
		public void Deserialize(BinaryReader reader)
		{
			this.Name = reader.ReadString();
			this.Hash = reader.ReadInt32();
			this.SourceStateId = reader.ReadInt32();
			this.DestinationStateId = reader.ReadInt32();
			this.IsMuted = reader.ReadBoolean();
			this.IsSolo = reader.ReadBoolean();
			this.ExitTime = reader.ReadSingle();
			this.Duration = reader.ReadSingle();
			this.HasExitTime = reader.ReadBoolean();
			this.DestinationStateOffset = reader.ReadSingle();
			this.InterruptionSource = (ETransitionInterruptionSource)reader.ReadInt16();
			this.IsOrderedInterruption = reader.ReadBoolean();
			short num = reader.ReadInt16();
			if (num != 0)
			{
				this.Conditions = new List<GClass1346.GClass1351>((int)num);
				for (int i = 0; i < (int)num; i++)
				{
					GClass1346.GClass1351 gclass = new GClass1346.GClass1351();
					gclass.Deserialize(reader);
					this.Conditions.Add(gclass);
				}
				return;
			}
			this.Conditions = new List<GClass1346.GClass1351>();
		}

		// Token: 0x06011C6C RID: 72812 RVA: 0x00238F7C File Offset: 0x0023717C
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1350)obj)));
		}

		// Token: 0x06011C6D RID: 72813 RVA: 0x00672A88 File Offset: 0x00670C88
		public override int GetHashCode()
		{
			return (((((((((((((this.Name != null) ? this.Name.GetHashCode() : 0) * 397 ^ this.Hash) * 397 ^ this.SourceStateId) * 397 ^ this.DestinationStateId) * 397 ^ this.IsMuted.GetHashCode()) * 397 ^ this.IsSolo.GetHashCode()) * 397 ^ this.ExitTime.GetHashCode()) * 397 ^ this.Duration.GetHashCode()) * 397 ^ this.HasExitTime.GetHashCode()) * 397 ^ ((this.Conditions != null) ? this.Conditions.GetHashCode() : 0)) * 397 ^ this.DestinationStateOffset.GetHashCode()) * 397 ^ (int)this.InterruptionSource) * 397 ^ this.IsOrderedInterruption.GetHashCode();
		}

		// Token: 0x06011C6E RID: 72814 RVA: 0x00672B7C File Offset: 0x00670D7C
		public bool method_0(GClass1346.GClass1350 other)
		{
			return this.Conditions == null == (other.Conditions == null) && (this.Conditions == null || this.Conditions.SequenceEqual(other.Conditions)) && (this.Name == other.Name && this.Hash == other.Hash && this.SourceStateId == other.SourceStateId && this.DestinationStateId == other.DestinationStateId && this.IsMuted == other.IsMuted && this.IsSolo == other.IsSolo && this.ExitTime.Equals(other.ExitTime) && this.Duration.Equals(other.Duration) && this.HasExitTime == other.HasExitTime && this.DestinationStateOffset.Equals(other.DestinationStateOffset) && this.InterruptionSource == other.InterruptionSource) && this.IsOrderedInterruption == other.IsOrderedInterruption;
		}

		// Token: 0x0400E4BC RID: 58556
		public string Name;

		// Token: 0x0400E4BD RID: 58557
		public int Hash;

		// Token: 0x0400E4BE RID: 58558
		public int SourceStateId;

		// Token: 0x0400E4BF RID: 58559
		public int DestinationStateId;

		// Token: 0x0400E4C0 RID: 58560
		public bool IsMuted;

		// Token: 0x0400E4C1 RID: 58561
		public bool IsSolo;

		// Token: 0x0400E4C2 RID: 58562
		public bool IsFixedDuration = true;

		// Token: 0x0400E4C3 RID: 58563
		public float ExitTime;

		// Token: 0x0400E4C4 RID: 58564
		public float Duration;

		// Token: 0x0400E4C5 RID: 58565
		public bool HasExitTime;

		// Token: 0x0400E4C6 RID: 58566
		public List<GClass1346.GClass1351> Conditions;

		// Token: 0x0400E4C7 RID: 58567
		public float DestinationStateOffset;

		// Token: 0x0400E4C8 RID: 58568
		public ETransitionInterruptionSource InterruptionSource;

		// Token: 0x0400E4C9 RID: 58569
		public bool IsOrderedInterruption;
	}

	// Token: 0x02002770 RID: 10096
	public class GClass1351 : ICloneable
	{
		// Token: 0x06011C70 RID: 72816 RVA: 0x00238FB9 File Offset: 0x002371B9
		public object Clone()
		{
			return new GClass1346.GClass1351
			{
				ParameterName = this.ParameterName,
				ParameterNameHash = this.ParameterNameHash,
				ConditionMode = this.ConditionMode,
				ThresholdValue = this.ThresholdValue
			};
		}

		// Token: 0x06011C71 RID: 72817 RVA: 0x00238FF0 File Offset: 0x002371F0
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.ParameterName);
			writer.Write(this.ParameterNameHash);
			writer.Write((short)this.ConditionMode);
			writer.Write(this.ThresholdValue);
		}

		// Token: 0x06011C72 RID: 72818 RVA: 0x00239023 File Offset: 0x00237223
		public void Deserialize(BinaryReader reader)
		{
			this.ParameterName = reader.ReadString();
			this.ParameterNameHash = reader.ReadInt32();
			this.ConditionMode = (GClass1345.EConditionModes)reader.ReadInt16();
			this.ThresholdValue = reader.ReadString();
		}

		// Token: 0x06011C73 RID: 72819 RVA: 0x00239055 File Offset: 0x00237255
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1351)obj)));
		}

		// Token: 0x06011C74 RID: 72820 RVA: 0x00672C88 File Offset: 0x00670E88
		public override int GetHashCode()
		{
			return ((((this.ParameterName != null) ? this.ParameterName.GetHashCode() : 0) * 397 ^ this.ParameterNameHash) * 397 ^ (int)this.ConditionMode) * 397 ^ ((this.ThresholdValue != null) ? this.ThresholdValue.GetHashCode() : 0);
		}

		// Token: 0x06011C75 RID: 72821 RVA: 0x00672CE4 File Offset: 0x00670EE4
		public bool method_0(GClass1346.GClass1351 other)
		{
			return this.ParameterName == other.ParameterName && this.ParameterNameHash == other.ParameterNameHash && this.ConditionMode == other.ConditionMode && this.ThresholdValue == other.ThresholdValue;
		}

		// Token: 0x0400E4CA RID: 58570
		public string ParameterName;

		// Token: 0x0400E4CB RID: 58571
		public int ParameterNameHash;

		// Token: 0x0400E4CC RID: 58572
		public GClass1345.EConditionModes ConditionMode;

		// Token: 0x0400E4CD RID: 58573
		public string ThresholdValue;
	}

	// Token: 0x02002771 RID: 10097
	public class GClass1352 : ICloneable
	{
		// Token: 0x06011C77 RID: 72823 RVA: 0x00672D34 File Offset: 0x00670F34
		public object Clone()
		{
			return new GClass1346.GClass1352
			{
				Name = this.Name,
				Hash = this.Hash,
				Type = this.Type,
				Value = this.Value,
				IsControlledByAnimationCurver = this.IsControlledByAnimationCurver,
				DefaultBoolValue = this.DefaultBoolValue,
				DefaultFloatValue = this.DefaultFloatValue,
				DefaultIntValue = this.DefaultIntValue
			};
		}

		// Token: 0x06011C78 RID: 72824 RVA: 0x00672DA8 File Offset: 0x00670FA8
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.Name);
			writer.Write(this.Hash);
			writer.Write((short)this.Type);
			writer.Write(this.Value);
			writer.Write(this.IsControlledByAnimationCurver);
			writer.Write(this.DefaultBoolValue);
			writer.Write(this.DefaultFloatValue);
			writer.Write(this.DefaultIntValue);
		}

		// Token: 0x06011C79 RID: 72825 RVA: 0x00672E18 File Offset: 0x00671018
		public void Deserialize(BinaryReader reader)
		{
			this.Name = reader.ReadString();
			this.Hash = reader.ReadInt32();
			this.Type = (ThresholdClass.EAnimatorValueType)reader.ReadInt16();
			this.Value = reader.ReadString();
			this.IsControlledByAnimationCurver = reader.ReadBoolean();
			this.DefaultBoolValue = reader.ReadBoolean();
			this.DefaultFloatValue = reader.ReadSingle();
			this.DefaultIntValue = reader.ReadInt32();
		}

		// Token: 0x06011C7A RID: 72826 RVA: 0x00672E88 File Offset: 0x00671088
		public bool method_0(GClass1346.GClass1352 other)
		{
			return this.Name == other.Name && this.Hash == other.Hash && this.Type == other.Type && this.Value == other.Value && this.IsControlledByAnimationCurver == other.IsControlledByAnimationCurver && this.DefaultBoolValue == other.DefaultBoolValue && this.DefaultFloatValue.Equals(other.DefaultFloatValue) && this.DefaultIntValue == other.DefaultIntValue;
		}

		// Token: 0x06011C7B RID: 72827 RVA: 0x0023908B File Offset: 0x0023728B
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.method_0((GClass1346.GClass1352)obj)));
		}

		// Token: 0x06011C7C RID: 72828 RVA: 0x00672F18 File Offset: 0x00671118
		public override int GetHashCode()
		{
			return ((((((((this.Name != null) ? this.Name.GetHashCode() : 0) * 397 ^ this.Hash) * 397 ^ (int)this.Type) * 397 ^ ((this.Value != null) ? this.Value.GetHashCode() : 0)) * 397 ^ this.IsControlledByAnimationCurver.GetHashCode()) * 397 ^ this.DefaultBoolValue.GetHashCode()) * 397 ^ this.DefaultFloatValue.GetHashCode()) * 397 ^ this.DefaultIntValue;
		}

		// Token: 0x0400E4CE RID: 58574
		public string Name;

		// Token: 0x0400E4CF RID: 58575
		public int Hash;

		// Token: 0x0400E4D0 RID: 58576
		public ThresholdClass.EAnimatorValueType Type;

		// Token: 0x0400E4D1 RID: 58577
		public string Value;

		// Token: 0x0400E4D2 RID: 58578
		public bool IsControlledByAnimationCurver;

		// Token: 0x0400E4D3 RID: 58579
		public bool DefaultBoolValue;

		// Token: 0x0400E4D4 RID: 58580
		public float DefaultFloatValue;

		// Token: 0x0400E4D5 RID: 58581
		public int DefaultIntValue;
	}

	// Token: 0x02002772 RID: 10098
	[CompilerGenerated]
	[Serializable]
	public class Class909
	{
		// Token: 0x06011C80 RID: 72832 RVA: 0x002390D5 File Offset: 0x002372D5
		public IEnumerable<GClass1346.GClass1350> method_0(CurrentStateAbstractClass s)
		{
			return s.GetOutTransitions().Select(new Func<TransitionClass, GClass1346.GClass1350>(GClass1346.Class909.class909_0.method_1));
		}

		// Token: 0x06011C81 RID: 72833 RVA: 0x00239101 File Offset: 0x00237301
		public GClass1346.GClass1350 method_1(TransitionClass t)
		{
			return t.smethod_16();
		}

		// Token: 0x06011C82 RID: 72834 RVA: 0x00239109 File Offset: 0x00237309
		public GClass1346.GClass1352 method_2(SpeedAnimParamClass p)
		{
			return p.smethod_9();
		}

		// Token: 0x06011C83 RID: 72835 RVA: 0x00239111 File Offset: 0x00237311
		public GClass1346.GClass1349 method_3(GClass1326 x)
		{
			return x.smethod_18();
		}

		// Token: 0x06011C84 RID: 72836 RVA: 0x00239119 File Offset: 0x00237319
		public GClass1346.GClass1351 method_4(GClass1345 c)
		{
			return c.smethod_17();
		}

		// Token: 0x0400E4D6 RID: 58582
		public static readonly GClass1346.Class909 class909_0 = new GClass1346.Class909();

		// Token: 0x0400E4D7 RID: 58583
		public static Func<TransitionClass, GClass1346.GClass1350> func_0;

		// Token: 0x0400E4D8 RID: 58584
		public static Func<CurrentStateAbstractClass, IEnumerable<GClass1346.GClass1350>> func_1;

		// Token: 0x0400E4D9 RID: 58585
		public static Func<SpeedAnimParamClass, GClass1346.GClass1352> func_2;

		// Token: 0x0400E4DA RID: 58586
		public static Func<GClass1326, GClass1346.GClass1349> func_3;

		// Token: 0x0400E4DB RID: 58587
		public static Func<GClass1345, GClass1346.GClass1351> func_4;
	}
}
