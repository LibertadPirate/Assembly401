using System;
using Newtonsoft.Json;

// Token: 0x020004B3 RID: 1203
public class CoreBotSettingsClass
{
	// Token: 0x060028AD RID: 10413 RVA: 0x00191D1B File Offset: 0x0018FF1B
	public static CoreBotSettingsClass Create(string coreTxt)
	{
		CoreBotSettingsClass coreBotSettingsClass = coreTxt.ParseJsonTo(Array.Empty<JsonConverter>());
		coreBotSettingsClass.Update();
		return coreBotSettingsClass;
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x00315364 File Offset: 0x00313564
	public void Update()
	{
		this.DELTA_SUPRESS_DISTANCE_SQRT = this.DELTA_SUPRESS_DISTANCE * this.DELTA_SUPRESS_DISTANCE;
		this.COVER_TOOFAR_FROM_BOSS_SQRT = this.COVER_TOOFAR_FROM_BOSS * this.COVER_TOOFAR_FROM_BOSS;
		this.MAX_DANGER_CARE_DIST_SQRT = this.MAX_DANGER_CARE_DIST * this.MAX_DANGER_CARE_DIST;
		this.GESTUS_DIST_ANSWERS_SQRT = this.GESTUS_DIST_ANSWERS * this.GESTUS_DIST_ANSWERS;
		this.DELTA_GRENADE_BEWARE_DIST_SQRT = this.DELTA_GRENADE_RUN_DIST * this.DELTA_GRENADE_RUN_DIST;
		float num = this.DELTA_GRENADE_RUN_DIST * 1.2f;
		this.DELTA_GRENADE_SAFE_DIST_SQRT = num * num;
		this.DIST_NOT_TO_GROUP_SQR = this.DIST_NOT_TO_GROUP * this.DIST_NOT_TO_GROUP;
		this.LAY_COEF = this.SIT_COEF;
	}

	// Token: 0x04001C63 RID: 7267
	public int SAVAGE_KILL_DIST = 90;

	// Token: 0x04001C64 RID: 7268
	public float SOUND_DOOR_BREACH_METERS = 35f;

	// Token: 0x04001C65 RID: 7269
	public float SOUND_DOOR_OPEN_METERS = 10f;

	// Token: 0x04001C66 RID: 7270
	public float STEP_NOISE_DELTA = 1f;

	// Token: 0x04001C67 RID: 7271
	public float JUMP_NOISE_DELTA = 1f;

	// Token: 0x04001C68 RID: 7272
	public int GUNSHOT_SPREAD = 280;

	// Token: 0x04001C69 RID: 7273
	public int GUNSHOT_SPREAD_SILENCE = 60;

	// Token: 0x04001C6A RID: 7274
	public float BASE_WALK_SPEREAD2 = 26f;

	// Token: 0x04001C6B RID: 7275
	public float MOVE_SPEED_COEF_MAX = 2.1f;

	// Token: 0x04001C6C RID: 7276
	public float SPEED_SERV_SOUND_COEF_A = 0.3f;

	// Token: 0x04001C6D RID: 7277
	public float SPEED_SERV_SOUND_COEF_B = 0.7f;

	// Token: 0x04001C6E RID: 7278
	public float G = 9.8f;

	// Token: 0x04001C6F RID: 7279
	public float STAY_COEF = 1f;

	// Token: 0x04001C70 RID: 7280
	public float SIT_COEF = 0.8f;

	// Token: 0x04001C71 RID: 7281
	public float LAY_COEF = 1f;

	// Token: 0x04001C72 RID: 7282
	public int MAX_ITERATIONS = 6;

	// Token: 0x04001C73 RID: 7283
	public float START_DIST_TO_COV = 12100f;

	// Token: 0x04001C74 RID: 7284
	public float MAX_DIST_TO_COV = 220f;

	// Token: 0x04001C75 RID: 7285
	public float CLOSE_POINTS = 3f;

	// Token: 0x04001C76 RID: 7286
	public int COUNT_TURNS = 5;

	// Token: 0x04001C77 RID: 7287
	public float SIMPLE_POINT_LIFE_TIME_SEC = 60f;

	// Token: 0x04001C78 RID: 7288
	public float DANGER_POINT_LIFE_TIME_SEC = 300f;

	// Token: 0x04001C79 RID: 7289
	public float DANGER_POWER = 38f;

	// Token: 0x04001C7A RID: 7290
	public float COVER_DIST_CLOSE = 10f;

	// Token: 0x04001C7B RID: 7291
	public float GOOD_DIST_TO_POINT = 7f;

	// Token: 0x04001C7C RID: 7292
	public float COVER_TOOFAR_FROM_BOSS = 20f;

	// Token: 0x04001C7D RID: 7293
	public float COVER_TOOFAR_FROM_BOSS_SQRT = 400f;

	// Token: 0x04001C7E RID: 7294
	public float MAX_Y_DIFF_TO_PROTECT = 1f;

	// Token: 0x04001C7F RID: 7295
	public float FLARE_POWER = 8f;

	// Token: 0x04001C80 RID: 7296
	public float MOVE_COEF = 1.2f;

	// Token: 0x04001C81 RID: 7297
	public float PRONE_POSE = 0.7f;

	// Token: 0x04001C82 RID: 7298
	public float LOWER_POSE = 1f;

	// Token: 0x04001C83 RID: 7299
	public float MAX_POSE = 1.5f;

	// Token: 0x04001C84 RID: 7300
	public float FLARE_TIME = 1.5f;

	// Token: 0x04001C85 RID: 7301
	public int MAX_REQUESTS__PER_GROUP = 10;

	// Token: 0x04001C86 RID: 7302
	public float UPDATE_GOAL_TIMER_SEC = 3.3f;

	// Token: 0x04001C87 RID: 7303
	public float DIST_NOT_TO_GROUP = 300f;

	// Token: 0x04001C88 RID: 7304
	public float DIST_NOT_TO_GROUP_SQR;

	// Token: 0x04001C89 RID: 7305
	public float LAST_SEEN_POS_LIFETIME = 120f;

	// Token: 0x04001C8A RID: 7306
	public float DELTA_GRENADE_START_TIME = 0.9f;

	// Token: 0x04001C8B RID: 7307
	public float DELTA_GRENADE_END_TIME = 5f;

	// Token: 0x04001C8C RID: 7308
	public float DELTA_GRENADE_RUN_DIST = 7f;

	// Token: 0x04001C8D RID: 7309
	public float DELTA_GRENADE_BEWARE_DIST_SQRT;

	// Token: 0x04001C8E RID: 7310
	public float DELTA_GRENADE_SAFE_DIST_SQRT;

	// Token: 0x04001C8F RID: 7311
	public float PATROL_MIN_LIGHT_DIST = 8f;

	// Token: 0x04001C90 RID: 7312
	public float HOLD_MIN_LIGHT_DIST = 3.5f;

	// Token: 0x04001C91 RID: 7313
	public float STANDART_BOT_PAUSE_DOOR = 0.5f;

	// Token: 0x04001C92 RID: 7314
	public float ARMOR_CLASS_COEF = 6f;

	// Token: 0x04001C93 RID: 7315
	public float SHOTGUN_POWER = 30f;

	// Token: 0x04001C94 RID: 7316
	public float RIFLE_POWER = 60f;

	// Token: 0x04001C95 RID: 7317
	public float PISTOL_POWER = 20f;

	// Token: 0x04001C96 RID: 7318
	public float SMG_POWER = 45f;

	// Token: 0x04001C97 RID: 7319
	public float SNIPE_POWER = 55f;

	// Token: 0x04001C98 RID: 7320
	public float GESTUS_PERIOD_SEC = 3f;

	// Token: 0x04001C99 RID: 7321
	public float GESTUS_AIMING_DELAY = 2.5f;

	// Token: 0x04001C9A RID: 7322
	public float GESTUS_REQUEST_LIFETIME = 10f;

	// Token: 0x04001C9B RID: 7323
	public float GESTUS_FIRST_STAGE_MAX_TIME = 5f;

	// Token: 0x04001C9C RID: 7324
	public float GESTUS_SECOND_STAGE_MAX_TIME = 2f;

	// Token: 0x04001C9D RID: 7325
	public int GESTUS_MAX_ANSWERS = 4;

	// Token: 0x04001C9E RID: 7326
	public int GESTUS_FUCK_TO_SHOOT = 3;

	// Token: 0x04001C9F RID: 7327
	public float GESTUS_DIST_ANSWERS = 6f;

	// Token: 0x04001CA0 RID: 7328
	public float GESTUS_DIST_ANSWERS_SQRT;

	// Token: 0x04001CA1 RID: 7329
	public float GESTUS_ANYWAY_CHANCE = 10f;

	// Token: 0x04001CA2 RID: 7330
	public float TALK_DELAY = 10f;

	// Token: 0x04001CA3 RID: 7331
	public bool CAN_SHOOT_TO_HEAD = true;

	// Token: 0x04001CA4 RID: 7332
	public bool CAN_TILT = true;

	// Token: 0x04001CA5 RID: 7333
	public float TILT_CHANCE = 100f;

	// Token: 0x04001CA6 RID: 7334
	public float MIN_BLOCK_DIST = 3f;

	// Token: 0x04001CA7 RID: 7335
	public float MIN_BLOCK_TIME = 5f;

	// Token: 0x04001CA8 RID: 7336
	public float COVER_SECONDS_AFTER_LOSE_VISION = 10f;

	// Token: 0x04001CA9 RID: 7337
	public float MIN_ARG_COEF = 0.3f;

	// Token: 0x04001CAA RID: 7338
	public float MAX_ARG_COEF = 100f;

	// Token: 0x04001CAB RID: 7339
	public float DEAD_AGR_DIST = 60f;

	// Token: 0x04001CAC RID: 7340
	public float MAX_DANGER_CARE_DIST_SQRT;

	// Token: 0x04001CAD RID: 7341
	public float MAX_DANGER_CARE_DIST = 230f;

	// Token: 0x04001CAE RID: 7342
	public int MIN_MAX_PERSON_SEARCH = 2;

	// Token: 0x04001CAF RID: 7343
	public float PERCENT_PERSON_SEARCH = 0.3f;

	// Token: 0x04001CB0 RID: 7344
	public float LOOK_ANYSIDE_BY_WALL_SEC_OF_ENEMY = 20f;

	// Token: 0x04001CB1 RID: 7345
	public float CLOSE_TO_WALL_ROTATE_BY_WALL_SQRT = 4f;

	// Token: 0x04001CB2 RID: 7346
	public int SHOOT_TO_CHANGE_RND_PART_MIN = 2;

	// Token: 0x04001CB3 RID: 7347
	public int SHOOT_TO_CHANGE_RND_PART_MAX = 5;

	// Token: 0x04001CB4 RID: 7348
	public float SHOOT_TO_CHANGE_RND_PART_DELTA = 9f;

	// Token: 0x04001CB5 RID: 7349
	public float FORMUL_COEF_DELTA_DIST = 2.6f;

	// Token: 0x04001CB6 RID: 7350
	public float FORMUL_COEF_DELTA_SHOOT = 1f;

	// Token: 0x04001CB7 RID: 7351
	public float FORMUL_COEF_DELTA_FRIEND_COVER = 15f;

	// Token: 0x04001CB8 RID: 7352
	public float SUSPETION_POINT_DIST_CHECK = 5f;

	// Token: 0x04001CB9 RID: 7353
	public int MAX_BASE_REQUESTS_PER_PLAYER = 1;

	// Token: 0x04001CBA RID: 7354
	public int MAX_HOLD_REQUESTS_PER_PLAYER = 3;

	// Token: 0x04001CBB RID: 7355
	public int MAX_GO_TO_REQUESTS_PER_PLAYER = 3;

	// Token: 0x04001CBC RID: 7356
	public int MAX_COME_WITH_ME_REQUESTS_PER_PLAYER = 1;

	// Token: 0x04001CBD RID: 7357
	public int MAX_GET_IN_COVER_REQUESTS_PER_PLAYER = 10;

	// Token: 0x04001CBE RID: 7358
	public int MAX_WAIT_REQUESTS_PER_PLAYER = 10;

	// Token: 0x04001CBF RID: 7359
	public float CORE_POINT_MAX_VALUE = 60f;

	// Token: 0x04001CC0 RID: 7360
	public int CORE_POINTS_MAX = 3;

	// Token: 0x04001CC1 RID: 7361
	public int CORE_POINTS_MIN = 1;

	// Token: 0x04001CC2 RID: 7362
	public bool BORN_POISTS_FREE_ONLY_FAREST_BOT;

	// Token: 0x04001CC3 RID: 7363
	public bool BORN_POINSTS_FREE_ONLY_FAREST_PLAYER;

	// Token: 0x04001CC4 RID: 7364
	public bool SCAV_GROUPS_TOGETHER = true;

	// Token: 0x04001CC5 RID: 7365
	public float LAY_DOWN_ANG_SHOOT = 40f;

	// Token: 0x04001CC6 RID: 7366
	public float HOLD_REQUEST_TIME_SEC = 240f;

	// Token: 0x04001CC7 RID: 7367
	public int TRIGGERS_DOWN_TO_RUN_WHEN_MOVE = 5;

	// Token: 0x04001CC8 RID: 7368
	public float MIN_DIST_TO_RUN_WHILE_ATTACK_MOVING = 5.5f;

	// Token: 0x04001CC9 RID: 7369
	public float MIN_DIST_TO_RUN_WHILE_ATTACK_MOVING_OTHER_ENEMIS = 10f;

	// Token: 0x04001CCA RID: 7370
	public float MIN_DIST_TO_STOP_RUN = 3.5f;

	// Token: 0x04001CCB RID: 7371
	public float JUMP_SPREAD_DIST = 25f;

	// Token: 0x04001CCC RID: 7372
	public int LOOK_TIMES_TO_KILL_PLAYER = 4;

	// Token: 0x04001CCD RID: 7373
	public int LOOK_TIMES_TO_KILL_BOT = 8;

	// Token: 0x04001CCE RID: 7374
	public float MOVING_AIM_COEF = 0.23f;

	// Token: 0x04001CCF RID: 7375
	public float VERTICAL_DIST_TO_IGNORE_SOUND = 116f;

	// Token: 0x04001CD0 RID: 7376
	public float DEFENCE_LEVEL_SHIFT;

	// Token: 0x04001CD1 RID: 7377
	public float MIN_DIST_CLOSE_DEF = 1.2f;

	// Token: 0x04001CD2 RID: 7378
	public bool USE_ID_PRIOR_WHO_GO;

	// Token: 0x04001CD3 RID: 7379
	public float SMOKE_GRENADE_RADIUS_COEF = 2f;

	// Token: 0x04001CD4 RID: 7380
	public int GRENADE_PRECISION = 4;

	// Token: 0x04001CD5 RID: 7381
	public int MAX_WARNS_BEFORE_KILL = 4;

	// Token: 0x04001CD6 RID: 7382
	public float CARE_ENEMY_ONLY_TIME = 30f;

	// Token: 0x04001CD7 RID: 7383
	public float MIDDLE_POINT_COEF = 0.5f;

	// Token: 0x04001CD8 RID: 7384
	public bool MAIN_TACTIC_ONLY_ATTACK = true;

	// Token: 0x04001CD9 RID: 7385
	public float LAST_DAMAGE_ACTIVE = 5f;

	// Token: 0x04001CDA RID: 7386
	public bool SHALL_DIE_IF_NOT_INITED = true;

	// Token: 0x04001CDB RID: 7387
	public float CHECK_BOT_INIT_TIME_SEC = 20f;

	// Token: 0x04001CDC RID: 7388
	public float WEAPON_ROOT_Y_OFFSET = 0.175f;

	// Token: 0x04001CDD RID: 7389
	public float DELTA_SUPRESS_DISTANCE_SQRT = 25f;

	// Token: 0x04001CDE RID: 7390
	public float DELTA_SUPRESS_DISTANCE = 5f;

	// Token: 0x04001CDF RID: 7391
	public float WAVE_COEF_LOW = 1f;

	// Token: 0x04001CE0 RID: 7392
	public float WAVE_COEF_MID = 1f;

	// Token: 0x04001CE1 RID: 7393
	public float WAVE_COEF_HIGH = 1f;

	// Token: 0x04001CE2 RID: 7394
	public float WAVE_COEF_HORDE = 2f;

	// Token: 0x04001CE3 RID: 7395
	public bool WAVE_ONLY_AS_ONLINE;

	// Token: 0x04001CE4 RID: 7396
	public float AI_DATA_POWER_RECALC = 3f;

	// Token: 0x04001CE5 RID: 7397
	public int LOCAL_BOTS_COUNT = 50;

	// Token: 0x04001CE6 RID: 7398
	public float ENEMY_TO_BE_CURRENT = 10f;

	// Token: 0x04001CE7 RID: 7399
	public float DELAY_BEFORE_ENEMY = 2f;

	// Token: 0x04001CE8 RID: 7400
	public float DIST_TO_BECOME_ENEMY = -1f;

	// Token: 0x04001CE9 RID: 7401
	public float PERIOD_NEXT_ACTION_SEC = 30f;

	// Token: 0x04001CEA RID: 7402
	public float PERIOD_NEXT_HELLO_ACTION_SEC = 30f;

	// Token: 0x04001CEB RID: 7403
	public int AXE_MAN_KILLS_END = 4;

	// Token: 0x04001CEC RID: 7404
	public int MAX_POINS_CHECK_TOTAL = 500;

	// Token: 0x04001CED RID: 7405
	public int MAX_POINS_CHECK_RAY = 100;

	// Token: 0x04001CEE RID: 7406
	public int IF_RAYSCAST_ON_DO_OFF_IT = 10;

	// Token: 0x04001CEF RID: 7407
	public float COVER_SEARCH_METERS_ADD = 2f;

	// Token: 0x04001CF0 RID: 7408
	public int GROUP_WAVE_SIZE_MAX = 5;

	// Token: 0x04001CF1 RID: 7409
	public bool CAN_ASSAULT_DANGER_ZONES;

	// Token: 0x04001CF2 RID: 7410
	public bool BOT_MOVE_CAST_ONLYVERTICAL;

	// Token: 0x04001CF3 RID: 7411
	public int MAX_SIMPLE_BOTS_IN_DELAY = 100;

	// Token: 0x04001CF4 RID: 7412
	public int SIMPLE_BOTS_IN_DELAY_PERIOD = 15;

	// Token: 0x04001CF5 RID: 7413
	public float SCAV_ATTACK_PERIOD = 120f;

	// Token: 0x04001CF6 RID: 7414
	public int USEC_HISTORY_ATTACKS_REMAIN = 3;

	// Token: 0x04001CF7 RID: 7415
	public bool ACTIVE_FORCE_ATTACK_EVENTS = true;

	// Token: 0x04001CF8 RID: 7416
	public bool ACTIVE_FORCE_KHOROVOD_EVENTS = true;

	// Token: 0x04001CF9 RID: 7417
	public bool ACTIVE_FOLLOW_PLAYER_EVENT = true;

	// Token: 0x04001CFA RID: 7418
	public bool ACTIVE_HALLOWEEN_ZOMBIES_EVENT;

	// Token: 0x04001CFB RID: 7419
	public bool START_ACTIVE_FOLLOW_PLAYER_EVENT;

	// Token: 0x04001CFC RID: 7420
	public bool START_ACTIVE_FORCE_ATTACK_PLAYER_EVENT;

	// Token: 0x04001CFD RID: 7421
	public int ACTIVE_FORCE_ATTACK_EVENTS_HOUR_START = -1;

	// Token: 0x04001CFE RID: 7422
	public string ACTIVE_FORCE_ATTACK_EVENTS_INTERACTABLE_IDS = "test1,test2";

	// Token: 0x04001CFF RID: 7423
	public string ACTIVE_FORCE_ATTACK_EVENTS_ZONE_IDS = "test1,test2";

	// Token: 0x04001D00 RID: 7424
	public bool ACTIVE_PATROL_GENERATOR_EVENT = true;
}
