using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020000D0 RID: 208
public class EFTHardSettings : ScriptableObject
{
	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06000552 RID: 1362 RVA: 0x00178FAA File Offset: 0x001771AA
	public static EFTHardSettings Instance
	{
		get
		{
			if (EFTHardSettings._instance != null)
			{
				return EFTHardSettings._instance;
			}
			Debug.LogError("Loading EFTHardSettings synchronously can cause CPU spikes. Please load it asynchronously using EFTHardSettings.Load before accessing Instance.");
			EFTHardSettings._instance = GClass861.Load<EFTHardSettings>("eftsettings");
			return EFTHardSettings._instance;
		}
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x0027CEFC File Offset: 0x0027B0FC
	public static Task Load()
	{
		EFTHardSettings.Struct1 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<EFTHardSettings.Struct1>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x0027CF38 File Offset: 0x0027B138
	public static void Set(string key, string value)
	{
		FieldInfo field = typeof(EFTHardSettings).GetField(key);
		if (field != null)
		{
			object value2;
			if (field.FieldType == typeof(int))
			{
				value2 = int.Parse(value);
			}
			else if (field.FieldType == typeof(float))
			{
				value2 = float.Parse(value);
			}
			else if (field.FieldType == typeof(string))
			{
				value2 = value;
			}
			else if (field.FieldType == typeof(bool))
			{
				value2 = bool.Parse(value);
			}
			else
			{
				if (!(field.FieldType == typeof(double)))
				{
					Debug.LogErrorFormat("value {0} of type {1} not supported", new object[]
					{
						value,
						field.FieldType
					});
					return;
				}
				value2 = double.Parse(value);
			}
			field.SetValue(EFTHardSettings.Instance, value2);
			return;
		}
		Debug.LogErrorFormat("key {0} not found", new object[]
		{
			key
		});
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00178FDD File Offset: 0x001771DD
	public bool CanAimInState(EPlayerState currentStateName)
	{
		if (this._noAimStatesHashSet == null)
		{
			this._noAimStatesHashSet = new HashSet<EPlayerState>(this.NO_AIM_STATES);
		}
		return !this._noAimStatesHashSet.Contains(currentStateName);
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00179007 File Offset: 0x00177207
	public BallisticPreset GetPresetFromCollider(BallisticCollider collider)
	{
		return this.ColliderPresets[collider.FindPresetIndex()];
	}

	// Token: 0x040004B6 RID: 1206
	public const string PATH = "eftsettings";

	// Token: 0x040004B7 RID: 1207
	private static EFTHardSettings _instance;

	// Token: 0x040004B8 RID: 1208
	public AnimationCurve PoseInertiaDamp;

	// Token: 0x040004B9 RID: 1209
	public AnimationCurve SpeedLimitAfterFall;

	// Token: 0x040004BA RID: 1210
	public AnimationCurve SpeedLimitDuration;

	// Token: 0x040004BB RID: 1211
	public AnimationCurve PoseInertiaOverFallDistance;

	// Token: 0x040004BC RID: 1212
	public AnimationCurve CrouchAccelerationWeightRange;

	// Token: 0x040004BD RID: 1213
	public AnimationCurve MovementAccelerationRange;

	// Token: 0x040004BE RID: 1214
	public float IdleStateMotionPreservation = 0.98f;

	// Token: 0x040004BF RID: 1215
	public float InertiaInputMaxSpeed = 100f;

	// Token: 0x040004C0 RID: 1216
	public float DecelerationSpeed = 1.5f;

	// Token: 0x040004C1 RID: 1217
	public AnimationCurve InertiaTiltCurve;

	// Token: 0x040004C2 RID: 1218
	public float StartingSprintSpeed = 0.5f;

	// Token: 0x040004C3 RID: 1219
	public AnimationCurve sprintSpeedInertiaCurve;

	// Token: 0x040004C4 RID: 1220
	public AnimationCurve PlaneHeightChangeCurve;

	// Token: 0x040004C5 RID: 1221
	public AnimationCurve PlaneVolumeCurve;

	// Token: 0x040004C6 RID: 1222
	public AnimationCurve AdditionalTimeCurve;

	// Token: 0x040004C7 RID: 1223
	[Header("Airdrop")]
	public float WindFactor = 3f;

	// Token: 0x040004C8 RID: 1224
	public float WindTurningOffHeight = 100f;

	// Token: 0x040004C9 RID: 1225
	public float ShakingCoef = 5f;

	// Token: 0x040004CA RID: 1226
	public float ShakingTime = 0.5f;

	// Token: 0x040004CB RID: 1227
	public Vector3 DebugWind = new Vector3(1f, 0f, 1f);

	// Token: 0x040004CC RID: 1228
	[Header("Swing")]
	public float TiltAngleDeceleration = 2.5f;

	// Token: 0x040004CD RID: 1229
	public float SwingSpeed = 0.3f;

	// Token: 0x040004CE RID: 1230
	public float MinTiltAngle = 10f;

	// Token: 0x040004CF RID: 1231
	public float MaxTiltAngle = 30f;

	// Token: 0x040004D0 RID: 1232
	public float MinSwingValue = 5f;

	// Token: 0x040004D1 RID: 1233
	[Header("Torque")]
	public float MaxTorque = 30f;

	// Token: 0x040004D2 RID: 1234
	public float TorqueDeceleration = 2f;

	// Token: 0x040004D3 RID: 1235
	public float ToqueMinValue = 5f;

	// Token: 0x040004D4 RID: 1236
	public float DeltaTimeModificator = 50f;

	// Token: 0x040004D5 RID: 1237
	public AnimationCurve XPositionCurve;

	// Token: 0x040004D6 RID: 1238
	public AnimationCurve YPositionCurve;

	// Token: 0x040004D7 RID: 1239
	public AnimationCurve ZPositionCurve;

	// Token: 0x040004D8 RID: 1240
	public AnimationCurve XRotationCurve;

	// Token: 0x040004D9 RID: 1241
	public AnimationCurve YRotationCurve;

	// Token: 0x040004DA RID: 1242
	public AnimationCurve ZRotationCurve;

	// Token: 0x040004DB RID: 1243
	[NotNull]
	public AnimationCurve DoorCurve;

	// Token: 0x040004DC RID: 1244
	public EPlayerState[] UnsuitableStates;

	// Token: 0x040004DD RID: 1245
	public float TinnitusEffectSpeedMultiplier = 3f;

	// Token: 0x040004DE RID: 1246
	public AnimationCurve TinnitusSound;

	// Token: 0x040004DF RID: 1247
	public AnimationCurve TinnitusLowpas;

	// Token: 0x040004E0 RID: 1248
	public AnimationCurve MainChannelLevel;

	// Token: 0x040004E1 RID: 1249
	public AnimationCurve StairsSoundOcclusionCurve;

	// Token: 0x040004E2 RID: 1250
	[Range(0f, 2f)]
	public float VerticalSoundFactor = 1f;

	// Token: 0x040004E3 RID: 1251
	public float SoundOcclusionUpdateInterval = 0.4f;

	// Token: 0x040004E4 RID: 1252
	public float SoundOcclusionWidening = 1f;

	// Token: 0x040004E5 RID: 1253
	public float ListenerOcclusionWidening = 1f;

	// Token: 0x040004E6 RID: 1254
	public float OcclusionHeight = 0.3f;

	// Token: 0x040004E7 RID: 1255
	public bool DebugRays;

	// Token: 0x040004E8 RID: 1256
	public Vector3[] BleedingCenters = new Vector3[]
	{
		new Vector3(0f, 0f, -1f),
		new Vector3(0f, 0f, -1f),
		new Vector3(0f, 0f, -1f),
		new Vector3(-1f, 0f, -0.5f),
		new Vector3(1f, 0f, -0.5f),
		new Vector3(-1f, 0f, -1f),
		new Vector3(1f, 0f, -1f),
		new Vector3(0f, 0f, 0f)
	};

	// Token: 0x040004E9 RID: 1257
	public float MAXIMUM_BODYPART_VELOCITY = 5f;

	// Token: 0x040004EA RID: 1258
	public float HIT_FORCE = 150f;

	// Token: 0x040004EB RID: 1259
	public float AIR_CONTROL_SAME_DIR = 1.2f;

	// Token: 0x040004EC RID: 1260
	public float AIR_CONTROL_BACK_DIR = 0.6f;

	// Token: 0x040004ED RID: 1261
	public float AIR_CONTROL_NONE_OR_ORT_DIR = 0.9f;

	// Token: 0x040004EE RID: 1262
	public float JumpTimeDescendingForStateEnter = 0.1f;

	// Token: 0x040004EF RID: 1263
	public float JumpTimeDescendingForStateExit = 0.3f;

	// Token: 0x040004F0 RID: 1264
	public float ObservedJumpTimeDescendingForStateExit = 0.4f;

	// Token: 0x040004F1 RID: 1265
	public float VaultingClimbOverTimeDescendingForStateEnter = 0.1f;

	// Token: 0x040004F2 RID: 1266
	public float VaultingClimbUpTimeDescendingForStateEnter = 0.3f;

	// Token: 0x040004F3 RID: 1267
	public float PICKUP_DELAY = 1f;

	// Token: 0x040004F4 RID: 1268
	public AnimationCurve CURVA;

	// Token: 0x040004F5 RID: 1269
	public float LOOT_RAYCAST_DISTANCE = 1f;

	// Token: 0x040004F6 RID: 1270
	public float DOOR_RAYCAST_DISTANCE = 0.75f;

	// Token: 0x040004F7 RID: 1271
	public float BEHIND_CAST = 0.3f;

	// Token: 0x040004F8 RID: 1272
	public float PLAYER_RAYCAST_DISTANCE = 2.5f;

	// Token: 0x040004F9 RID: 1273
	public float CULL_RECOIL = 10f;

	// Token: 0x040004FA RID: 1274
	public float CULL_GROUNDER = 40f;

	// Token: 0x040004FB RID: 1275
	public float CULL_GROUNDER_QUALITY = 10f;

	// Token: 0x040004FC RID: 1276
	[Header("Player.AudioController")]
	public AnimationCurve SoundRolloff;

	// Token: 0x040004FD RID: 1277
	public AnimationCurve SpreadCurve;

	// Token: 0x040004FE RID: 1278
	public float TURN_SOUND_DELAY = 0.5f;

	// Token: 0x040004FF RID: 1279
	public float TURN_ANGLE = 45f;

	// Token: 0x04000500 RID: 1280
	public float GEAR_SOUND_DELAY = 0.2f;

	// Token: 0x04000501 RID: 1281
	public AnimationCurve LOWER_LOWPASS;

	// Token: 0x04000502 RID: 1282
	public AnimationCurve UPPER_LOWPASS;

	// Token: 0x04000503 RID: 1283
	public LayerMask GunshotMask;

	// Token: 0x04000504 RID: 1284
	public LayerMask BaseMask;

	// Token: 0x04000505 RID: 1285
	public Vector2 VERTICAL_DOT_RANGE;

	// Token: 0x04000506 RID: 1286
	public Vector2 VERTICAL_DOT_RANGE_STAIRS;

	// Token: 0x04000507 RID: 1287
	public AnimationCurve VOLUME_BY_FLOOR_THICKNESS;

	// Token: 0x04000508 RID: 1288
	public bool SqrRootDecay;

	// Token: 0x04000509 RID: 1289
	public Vector2 ABOVE_OR_BELOW = new Vector2(2f, -2f);

	// Token: 0x0400050A RID: 1290
	public Vector2 ABOVE_OR_BELOW_STAIRS = new Vector2(2f, -2f);

	// Token: 0x0400050B RID: 1291
	[Header("Weapon")]
	public float STOP_AIMING_AT;

	// Token: 0x0400050C RID: 1292
	public bool OFFSET_FOLDED_WEAPON = true;

	// Token: 0x0400050D RID: 1293
	public double IDLING_MAX_TIME = 300.0;

	// Token: 0x0400050E RID: 1294
	public Weapon.EMalfunctionState FORCE_MALFUNCTION;

	// Token: 0x0400050F RID: 1295
	public bool FORCE_MALFUNCTION_LOOPED;

	// Token: 0x04000510 RID: 1296
	public bool FORCE_MALFUNCTION_ONCE;

	// Token: 0x04000511 RID: 1297
	public bool NEXT_MALF_IS_UNKNOWN;

	// Token: 0x04000512 RID: 1298
	public float FORCE_NEXT_MALF_CHANCE = -1f;

	// Token: 0x04000513 RID: 1299
	public int FORCE_MALFUNCTION_IN_SHOT;

	// Token: 0x04000514 RID: 1300
	public LayerMask WEAPON_OCCLUSION_LAYERS;

	// Token: 0x04000515 RID: 1301
	public LayerMask WEAPON_OCCLUSION_SERVER_LAYERS;

	// Token: 0x04000516 RID: 1302
	public bool OVERHEAT_ALLOW_REDUCE_COI = true;

	// Token: 0x04000517 RID: 1303
	public bool OVERHEAT_ALLOW_BARREL_MOVE = true;

	// Token: 0x04000518 RID: 1304
	public float OVERHEAT_INCREASE_MULT = 1f;

	// Token: 0x04000519 RID: 1305
	public float DURABILITY_LOSS_MULT = 1f;

	// Token: 0x0400051A RID: 1306
	public float SCOPE_ROTATION_THRESHOLD = 1f;

	// Token: 0x0400051B RID: 1307
	[Header("Shell Shot Extraction")]
	public Vector2 SHELLS_EXCTRACT_FORCE_X_RANGE = new Vector2(1f, 2f);

	// Token: 0x0400051C RID: 1308
	public Vector2 SHELLS_EXCTRACT_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	// Token: 0x0400051D RID: 1309
	public Vector2 SHELLS_EXCTRACT_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	// Token: 0x0400051E RID: 1310
	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_X = new Vector2(2f, 5f);

	// Token: 0x0400051F RID: 1311
	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	// Token: 0x04000520 RID: 1312
	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	// Token: 0x04000521 RID: 1313
	public float SHELL_FORCE_MULTIPLIER = 1f;

	// Token: 0x04000522 RID: 1314
	[Header("Shell MISFIRE Extraction")]
	public Vector2 SHELLS_MISFIRE_FORCE_X_RANGE = new Vector2(1f, 2f);

	// Token: 0x04000523 RID: 1315
	public Vector2 SHELLS_MISFIRE_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	// Token: 0x04000524 RID: 1316
	public Vector2 SHELLS_MISFIRE_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	// Token: 0x04000525 RID: 1317
	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_X = new Vector2(2f, 5f);

	// Token: 0x04000526 RID: 1318
	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	// Token: 0x04000527 RID: 1319
	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	// Token: 0x04000528 RID: 1320
	[Header("Shell JAM Extraction")]
	public Vector2 SHELLS_JAM_FORCE_X_RANGE = new Vector2(1f, 2f);

	// Token: 0x04000529 RID: 1321
	public Vector2 SHELLS_JAM_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	// Token: 0x0400052A RID: 1322
	public Vector2 SHELLS_JAM_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	// Token: 0x0400052B RID: 1323
	public Vector2 SHELLS_JAM_ROTATION_RANGE_X = new Vector2(2f, 5f);

	// Token: 0x0400052C RID: 1324
	public Vector2 SHELLS_JAM_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	// Token: 0x0400052D RID: 1325
	public Vector2 SHELLS_JAM_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	// Token: 0x0400052E RID: 1326
	[Header("Grenade")]
	public float GrenadeForce = 20f;

	// Token: 0x0400052F RID: 1327
	public ForceMode GrenadeForceMode = ForceMode.Impulse;

	// Token: 0x04000530 RID: 1328
	[Header("Visual Effects")]
	public bool PLAYER_HIT_DECALS_ENEBLED = true;

	// Token: 0x04000531 RID: 1329
	public bool HIT_EFFECTS_ENABLED = true;

	// Token: 0x04000532 RID: 1330
	public bool HEAT_EMITTER_ENABLED = true;

	// Token: 0x04000533 RID: 1331
	public bool SHOT_EFFECTS_ENABLED = true;

	// Token: 0x04000534 RID: 1332
	public bool DEFERRED_DECALS_ENABLED = true;

	// Token: 0x04000535 RID: 1333
	public bool STATIC_DEFERRED_DECALS_ENABLED = true;

	// Token: 0x04000536 RID: 1334
	[Header("Player")]
	public AnimationCurve SprintSpeedImitatorCurve;

	// Token: 0x04000537 RID: 1335
	public AnimationCurve WalkSpeedImitatorCurve;

	// Token: 0x04000538 RID: 1336
	public AnimationCurve ObservedPlayerStepsImitatorCurve;

	// Token: 0x04000539 RID: 1337
	public AnimationCurve ObservedPlayerSprintImitatorCurve;

	// Token: 0x0400053A RID: 1338
	public float SIDESTEP_TO_MOVE_DURATION = 0.333f;

	// Token: 0x0400053B RID: 1339
	public float HumanPyramidExtraDepenetration = 2f;

	// Token: 0x0400053C RID: 1340
	public float HumanPyramidSlopeLength = 0.70711356f;

	// Token: 0x0400053D RID: 1341
	public bool IS_CHARACTER_SPEED_OVERRIDDEN;

	// Token: 0x0400053E RID: 1342
	[Range(0f, 1f)]
	public float OVERRIDDEN_CHARACTER_SPEED = 1f;

	// Token: 0x0400053F RID: 1343
	public float PRONE_ALIGN_SPEED = 5f;

	// Token: 0x04000540 RID: 1344
	public AnimationCurve SWAY_STRENGTH_PER_KG;

	// Token: 0x04000541 RID: 1345
	public AnimationCurve DISPLACEMENT_STRENGTH_PER_KG;

	// Token: 0x04000542 RID: 1346
	public Vector2 MOUSE_LOOK_HORIZONTAL_LIMIT = new Vector2(-40f, 40f);

	// Token: 0x04000543 RID: 1347
	public Vector2 MOUSE_LOOK_VERTICAL_LIMIT = new Vector2(-50f, 20f);

	// Token: 0x04000544 RID: 1348
	public float MOUSE_LOOK_LIMIT_IN_AIMING_COEF = 0.7f;

	// Token: 0x04000545 RID: 1349
	[SerializeField]
	private EPlayerState[] NO_AIM_STATES;

	// Token: 0x04000546 RID: 1350
	public float DELTA_SPEED = 0.05f;

	// Token: 0x04000547 RID: 1351
	public Vector2 SWAY_DAMPING_NORMAL_DAMAGED;

	// Token: 0x04000548 RID: 1352
	public Vector2 SWAY_FREQ_NORMAL_DAMAGED;

	// Token: 0x04000549 RID: 1353
	public float DELTA_LEVEL = 0.1f;

	// Token: 0x0400054A RID: 1354
	public float DIRECTION_LERP_SPEED = 10f;

	// Token: 0x0400054B RID: 1355
	public float HANDS_TO_BODY_MAX_ANGLE = 45f;

	// Token: 0x0400054C RID: 1356
	public float POSE_CHANGING_SPEED = 3f;

	// Token: 0x0400054D RID: 1357
	public float TILT_CHANGING_SPEED = 10f;

	// Token: 0x0400054E RID: 1358
	public float CHARACTER_SPEED_CHANGING_SPEED = 3f;

	// Token: 0x0400054F RID: 1359
	public float TRANSFORM_ROTATION_LERP_SPEED = 50f;

	// Token: 0x04000550 RID: 1360
	public AnimationCurve DIRECTION_CURVE;

	// Token: 0x04000551 RID: 1361
	public AnimationCurve LIFT_VELOCITY_BY_SPEED;

	// Token: 0x04000552 RID: 1362
	public AnimationCurve JUMP_DELAY_BY_SPEED;

	// Token: 0x04000553 RID: 1363
	public float AIR_MIN_SPEED;

	// Token: 0x04000554 RID: 1364
	public float AIR_LERP;

	// Token: 0x04000555 RID: 1365
	public LayerMask MOVEMENT_MASK;

	// Token: 0x04000556 RID: 1366
	public bool MED_EFFECT_USING_PANEL;

	// Token: 0x04000557 RID: 1367
	[Header("Roll State Parameters")]
	public bool UseRibcage = true;

	// Token: 0x04000558 RID: 1368
	public Vector3 RollCheckShift = new Vector3(0.65f, 0f, -0.2f);

	// Token: 0x04000559 RID: 1369
	public Vector3 RollCheckSize = new Vector3(0.5f, 0.1f, 2.4f);

	// Token: 0x0400055A RID: 1370
	public Vector3 ProneTiltCheckShift = new Vector3(0.65f, 0f, -0.2f);

	// Token: 0x0400055B RID: 1371
	public Vector3 ProneTiltCheckSize = new Vector3(0.5f, 0.1f, 2.4f);

	// Token: 0x0400055C RID: 1372
	public float RollCheckGroundCastLength = 0.3f;

	// Token: 0x0400055D RID: 1373
	[Header("Ballistic")]
	public BallisticPreset[] ColliderPresets;

	// Token: 0x0400055E RID: 1374
	public float DECAL_SHIFT = 0.1f;

	// Token: 0x0400055F RID: 1375
	public float AIM_PROCEDURAL_INTENSITY = 0.75f;

	// Token: 0x04000560 RID: 1376
	public float PROCEDURAL_INTENSITY_AT_ZERO_LEVEL_POSE = 0.75f;

	// Token: 0x04000561 RID: 1377
	[Header("BallisticEffects")]
	public float DRAW_BLOOD_ON_WALLS_MAX_DISTANCE = 5f;

	// Token: 0x04000562 RID: 1378
	public float DRAW_BLEEDING_MAX_DISTANCE = 10f;

	// Token: 0x04000563 RID: 1379
	public LayerMask ENVIRONMENT_HIT_MASK = -1;

	// Token: 0x04000564 RID: 1380
	public bool DRAW_DEFERRED_DECALS = true;

	// Token: 0x04000565 RID: 1381
	[Header("Door")]
	public float DOOR_BREACH_THRESHOLD = 0.8f;

	// Token: 0x04000566 RID: 1382
	[Header("Icons")]
	public StaticIcons StaticIcons;

	// Token: 0x04000567 RID: 1383
	public ChatSpecialIconSettings ChatSpecialIconSettings;

	// Token: 0x04000568 RID: 1384
	public Quaternion[] LEFT_HAND_QTS;

	// Token: 0x04000569 RID: 1385
	public Quaternion[] RIGHT_HAND_QTS;

	// Token: 0x0400056A RID: 1386
	[Header("Culling")]
	public float CULLING_PLAYER_SPHERE_RADIUS = 1f;

	// Token: 0x0400056B RID: 1387
	public float CULLING_PLAYER_SPHERE_DEAD_BODY_RADIUS = 1.5f;

	// Token: 0x0400056C RID: 1388
	public Vector3 CULLING_PLAYER_SPHERE_SHIFT = new Vector3(0f, 1f, 0f);

	// Token: 0x0400056D RID: 1389
	public float CULLING_PLAYER_DEAD_BODY_DISTANCE = 5f;

	// Token: 0x0400056E RID: 1390
	public float CULLING_PLAYER_DISTANCE = 30f;

	// Token: 0x0400056F RID: 1391
	public float CULLING_PLAYER_BALLISTICS_ANGLE = 45f;

	// Token: 0x04000570 RID: 1392
	public float PATRONS_MANIPULATIONS_VISIBLE_DISTANCE = 10f;

	// Token: 0x04000571 RID: 1393
	public float FLYING_SHELLS_VISIBLE_DISTANCE = 25f;

	// Token: 0x04000572 RID: 1394
	[Header("-------- Simple character controller")]
	public float SIMPLE_CHARACTER_CONTROLLER_FIXED_DELTA_DISTANCE = 0.3f;

	// Token: 0x04000573 RID: 1395
	public LayerMask TriggersCastLayerMask;

	// Token: 0x04000574 RID: 1396
	public LayerMask TriggersCastLayerMaskForObservedPlayers;

	// Token: 0x04000575 RID: 1397
	public LayerMask ServerTriggersCastLayerMask;

	// Token: 0x04000576 RID: 1398
	public float HoboCastTimeBreakInterval = 0.5f;

	// Token: 0x04000577 RID: 1399
	public float DelayToOpenContainer = 0.5f;

	// Token: 0x04000578 RID: 1400
	public float GrenadeFullSyncDelay = 5f;

	// Token: 0x04000579 RID: 1401
	public bool DisableDoorColliderOnInteraction;

	// Token: 0x0400057A RID: 1402
	public float AnimatorCullDistance = 10f;

	// Token: 0x0400057B RID: 1403
	public AnimationCurve StrafeInertionCurve;

	// Token: 0x0400057C RID: 1404
	public float StrafeInertionCoefficient;

	// Token: 0x0400057D RID: 1405
	[Header("Shells")]
	public EFTHardSettings.ShellsSettings Shells = new EFTHardSettings.ShellsSettings();

	// Token: 0x0400057E RID: 1406
	[Tooltip("This option will enable high quallity physics simulation if loot volume (size.x * size.y * size.z) is less than value\nNote: Continuous Collision Detection is only supported for Rigidbodies with Sphere-, Capsule- or BoxColliders")]
	public float LootVolumeForHighQuallityPhysicsClient = 0.0001f;

	// Token: 0x0400057F RID: 1407
	public float LootVolumeForHighQuallityPhysicsServer = 999f;

	// Token: 0x04000580 RID: 1408
	public float ThrowLootMakeVisibleDelay = 0.15f;

	// Token: 0x04000581 RID: 1409
	[Header("Corpse")]
	public float CorpseEnergyToSleep = 0.05f;

	// Token: 0x04000582 RID: 1410
	public float CorpseMaxDepenetrationVelocity = 4f;

	// Token: 0x04000583 RID: 1411
	public float CorpseApplyHardSyncMinDistanceSqr = 2500f;

	// Token: 0x04000584 RID: 1412
	public float MaxSmoothPhysicsDeltaTime = 0.03f;

	// Token: 0x04000585 RID: 1413
	private HashSet<EPlayerState> _noAimStatesHashSet;

	// Token: 0x04000586 RID: 1414
	public bool DEBUG_CORPSE_PHYSICS;

	// Token: 0x020021F8 RID: 8696
	[Serializable]
	public class ShellsSettings
	{
		// Token: 0x0400CF6E RID: 53102
		public float radius = 0.001f;

		// Token: 0x0400CF6F RID: 53103
		[Tooltip("Playback speed")]
		public float playMult = 1f;

		// Token: 0x0400CF70 RID: 53104
		[Tooltip("Bigger value for better smoothness")]
		public int maxCastCount = 10;

		// Token: 0x0400CF71 RID: 53105
		public float deltaTimeStep = 0.3f;

		// Token: 0x0400CF72 RID: 53106
		public float randomReboundSpread = 0.25f;

		// Token: 0x0400CF73 RID: 53107
		[Tooltip("intial speed")]
		public float velocityMult = 1f;

		// Token: 0x0400CF74 RID: 53108
		public float velocityRotation;

		// Token: 0x0400CF75 RID: 53109
		public float bounceSpeedMult = 1f;

		// Token: 0x0400CF76 RID: 53110
		public float enforceSurfaceNormals = 1f;

		// Token: 0x0400CF77 RID: 53111
		public Vector2 ReboundRotationX;

		// Token: 0x0400CF78 RID: 53112
		public Vector2 ReboundRotationY;

		// Token: 0x0400CF79 RID: 53113
		public Vector2 ReboundRotationZ;

		// Token: 0x0400CF7A RID: 53114
		public bool showDebug;
	}
}
