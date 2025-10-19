using System;

// Token: 0x020004C1 RID: 1217
[Serializable]
public class BotGlobalShootData
{
	// Token: 0x06002907 RID: 10503 RVA: 0x00191F39 File Offset: 0x00190139
	public void Update()
	{
		this.FAR_DIST_ENEMY_SQR = this.FAR_DIST_ENEMY * this.FAR_DIST_ENEMY;
		this.RUN_DIST_NO_AMMO_SQRT = this.RUN_DIST_NO_AMMO * this.RUN_DIST_NO_AMMO;
	}

	// Token: 0x04001E1A RID: 7706
	[GAttribute4("Кулдаун очередного переключения на подствольный гранатомёт. В секундах")]
	public float SWITCH_TO_UNDERBARREL_WEAPON_COOLDOWN = 10f;

	// Token: 0x04001E1B RID: 7707
	[GAttribute4("Минимальное время в секундах для проверки принудительного переключения на подствол во время боя")]
	public float MIN_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER = 1.5f;

	// Token: 0x04001E1C RID: 7708
	[GAttribute4("Максимальное время в секундах для проверки принудительного переключения на подствол во время боя")]
	public float MAX_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER = 3f;

	// Token: 0x04001E1D RID: 7709
	[GAttribute4("Максимальное время в секундах после того как цель вышла из прямой видимости для переключения на подствольный гранатомёт.")]
	public float MAX_TIME_SEEN_TO_SWITCH_TO_GRENADE_LAUNCHER = 5f;

	// Token: 0x04001E1E RID: 7710
	[GAttribute4("Максимальное количество попыток выстрелов подряд из подствольного гранатамёта.")]
	public uint MAX_SUCCESS_GRENADE_LAUNCHER_SHOOT_ATTEMPTS = 10U;

	// Token: 0x04001E1F RID: 7711
	[GAttribute4("0-100. Вероятность очередного выстрела из подствольного гранатамёта. ")]
	public float SHOOT_PROBABILITY_GRENADE_LAUNCHER = 50f;

	// Token: 0x04001E20 RID: 7712
	[GAttribute4("Коэфициент в формуле расчёта минимальной дистанции ведения огня с подствольного гранатамёта")]
	public float LOW_DIST_K_FOR_GRENADE_LAUNCHER = 1.1f;

	// Token: 0x04001E21 RID: 7713
	[GAttribute4("Минимальная дистанция до цели в метрах, для переключения на подствольный гранатомёт")]
	public float DEFAULT_LOW_DIST_TO_USE_GRENADE_LAUNCHER = 18f;

	// Token: 0x04001E22 RID: 7714
	[GAttribute4("Порог дистанции до ещё одной цели рядом с текущей")]
	public float DISTANCE_TO_TARGET_NEAR_ENEMY_TRESHOLD = 12.5f;

	// Token: 0x04001E23 RID: 7715
	[GAttribute4("Отклонение гистерезиса дистанции до ещё одной цели рядом с текущей")]
	public float DISTANCE_TO_TARGET_NEAR_ENEMY_DEVIATION = 2.5f;

	// Token: 0x04001E24 RID: 7716
	[GAttribute4("Время за которое отдача уйдет")]
	public float RECOIL_TIME_NORMALIZE = 4f;

	// Token: 0x04001E25 RID: 7717
	[GAttribute4("НАсколько высоко подскочит отдача вверх в метрах в зависимостии от расстояния")]
	public float RECOIL_PER_METER = 0.3f;

	// Token: 0x04001E26 RID: 7718
	[GAttribute4("НАсколько высоко подскочит отдача вверх в метрах в зависимостии от расстояния")]
	public float MAX_RECOIL_PER_METER = 0.2f;

	// Token: 0x04001E27 RID: 7719
	[GAttribute4("НАсколько высоко подскочит отдача вбок в зависимостии от вертикальной отдачи")]
	public float HORIZONT_RECOIL_COEF = 0.4f;

	// Token: 0x04001E28 RID: 7720
	[GAttribute4("Перерыв между выстрелами.")]
	public float WAIT_NEXT_SINGLE_SHOT = 0.3f;

	// Token: 0x04001E29 RID: 7721
	[GAttribute4("Перерыв между выстрелами стационарка пулевая.")]
	public float WAIT_NEXT_STATIONARY_BULLET = 0.3f;

	// Token: 0x04001E2A RID: 7722
	[GAttribute4("Перерыв между выстрелами стационарко гранатомет.")]
	public float WAIT_NEXT_STATIONARY_GRENADE = 0.3f;

	// Token: 0x04001E2B RID: 7723
	[GAttribute4("Максимальный перерыв между выстремами для снайперов базовый")]
	public float WAIT_NEXT_SINGLE_SHOT_LONG_MAX = 3.3f;

	// Token: 0x04001E2C RID: 7724
	[GAttribute4("Минимальный")]
	public float WAIT_NEXT_SINGLE_SHOT_LONG_MIN = 0.8f;

	// Token: 0x04001E2D RID: 7725
	[GAttribute4("Перерыв между сериями выстрелов для заражённых")]
	public float NEXT_SINGLE_SHOT_PAUSE = 5f;

	// Token: 0x04001E2E RID: 7726
	[GAttribute4("Минимальная длина серии выстрелов для заражённых")]
	public float SINGLE_SHOT_SERIES_TIME_MIN = 9f;

	// Token: 0x04001E2F RID: 7727
	[GAttribute4("Максимальная длина серии выстрелов для заражённых")]
	public float SINGLE_SHOT_SERIES_TIME_MAX = 11f;

	// Token: 0x04001E30 RID: 7728
	[GAttribute4("Использовать серии одиночных выстрелов для заражённых")]
	public bool USE_SINGLE_SHOT_SERIES;

	// Token: 0x04001E31 RID: 7729
	[GAttribute4("Коэфициент зависимости частоты выстрелов снайперов (каждые Х метров - примерно сек)")]
	public float MARKSMAN_DIST_SEK_COEF = 44f;

	// Token: 0x04001E32 RID: 7730
	[GAttribute4("Сколько будет зажат палец курсе при одиночном огне")]
	public float FINGER_HOLD_SINGLE_SHOT = 0.14f;

	// Token: 0x04001E33 RID: 7731
	[GAttribute4("Сколько будет зажат палец  курсе при огне стационарке пулемете")]
	public float FINGER_HOLD_STATIONARY_BULLET = 0.14f;

	// Token: 0x04001E34 RID: 7732
	[GAttribute4("Сколько будет зажат палец  курсе при огне стационарке гранатомете")]
	public float FINGER_HOLD_STATIONARY_GRENADE = 0.14f;

	// Token: 0x04001E35 RID: 7733
	[GAttribute4("Сколько будем зажат палец на курсе при автоматическом огне")]
	public float BASE_AUTOMATIC_TIME = 0.1f;

	// Token: 0x04001E36 RID: 7734
	[GAttribute4("Коэфициент разлета при автоматической стрельбе")]
	public float AUTOMATIC_FIRE_SCATTERING_COEF = 2.5f;

	// Token: 0x04001E37 RID: 7735
	[GAttribute4("Шанс переключится в автоматический огонь еа старте игры")]
	public float CHANCE_TO_CHANGE_TO_AUTOMATIC_FIRE_100 = 76f;

	// Token: 0x04001E38 RID: 7736
	[GAttribute4("Минимальная дельта по стрельбе оружия для укрытий")]
	public float FAR_DIST_ENEMY = 20f;

	// Token: 0x04001E39 RID: 7737
	[GAttribute4("Если выстрелов из укрытия было сделно больше чем Х то возвращается в укрытие")]
	public int SHOOT_FROM_COVER = 4;

	// Token: 0x04001E3A RID: 7738
	[GAttribute4("")]
	public float FAR_DIST_ENEMY_SQR;

	// Token: 0x04001E3B RID: 7739
	[GAttribute4("Коэфициент на каоторы домнажается эффективная дистанция стрельбы что бы получить максимальную дистанцию стельбы.")]
	public float MAX_DIST_COEF = 1.35f;

	// Token: 0x04001E3C RID: 7740
	[GAttribute4("типа скорострельность 600 в мин => 10 в сек => 1 в 0.1 сек.")]
	public float RECOIL_DELTA_PRESS = 0.15f;

	// Token: 0x04001E3D RID: 7741
	[GAttribute4("Ессли враг дальше чем Х и у бота закончились патроны то он побежит в укрытие и перезарядится там.")]
	public float RUN_DIST_NO_AMMO = 25f;

	// Token: 0x04001E3E RID: 7742
	[GAttribute4("")]
	public float RUN_DIST_NO_AMMO_SQRT;

	// Token: 0x04001E3F RID: 7743
	[GAttribute4("Сколько раз надо несмочь выстрелить что бы не пытаться дальше стрелять, а пойти попрятаться.")]
	public int CAN_SHOOTS_TIME_TO_AMBUSH = 3;

	// Token: 0x04001E40 RID: 7744
	[GAttribute4("Если враг был виден более NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_SEC сек назад и в магазине меньше чем Х патронов то перезарядится")]
	public float NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_PERCENT = 0.4f;

	// Token: 0x04001E41 RID: 7745
	[GAttribute4("")]
	public float NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_SEC = 2f;

	// Token: 0x04001E42 RID: 7746
	[GAttribute4("Если врагов давно небыло и в магазине меньше чем Х процентов патронов то перезарядится")]
	public float RELOAD_PECNET_NO_ENEMY = 0.6f;

	// Token: 0x04001E43 RID: 7747
	[GAttribute4("Шанс поменять оружие если кончились патроны.")]
	public float CHANCE_TO_CHANGE_WEAPON = 100f;

	// Token: 0x04001E44 RID: 7748
	[GAttribute4("Шанс поменять оружие если кончились патроны иу врага есть шлем.")]
	public float CHANCE_TO_CHANGE_WEAPON_WITH_HELMET = 100f;

	// Token: 0x04001E45 RID: 7749
	[GAttribute4("бот будет менять оружие только если враг дальше чем Х.")]
	public float LOW_DIST_TO_CHANGE_WEAPON = 10f;

	// Token: 0x04001E46 RID: 7750
	[GAttribute4("бот будет менять оружие только если враг ближе чем Х.")]
	public float FAR_DIST_TO_CHANGE_WEAPON = 50f;

	// Token: 0x04001E47 RID: 7751
	[GAttribute4("Настолько противник будет считаться засапрешеным если его сапрсить пулями")]
	public float SUPPRESS_BY_SHOOT_TIME = 6f;

	// Token: 0x04001E48 RID: 7752
	[GAttribute4("Сколько раз надо нажать на спуск что бы противник стал засапрешеным")]
	public int SUPPRESS_TRIGGERS_DOWN = 3;

	// Token: 0x04001E49 RID: 7753
	[GAttribute4("Сколько раз надо нажать на спуск что бы противник стал засапрешеным при условии списка точек")]
	public int SUPPRESS_TRIGGERS_DOWN_AS_LIST = 6;

	// Token: 0x04001E4A RID: 7754
	[GAttribute4("")]
	public float DIST_TO_CHANGE_TO_MAIN = 15f;

	// Token: 0x04001E4B RID: 7755
	[GAttribute4("Дистанция от врага при которой бот покинет АГС_17. ")]
	public float AGS_17_DIST_TO_LEAVE = 25f;

	// Token: 0x04001E4C RID: 7756
	[GAttribute4("Дистанция с которой можно бить/начать комбо")]
	public float DIST_TO_HIT_MELEE = 2f;

	// Token: 0x04001E4D RID: 7757
	[GAttribute4("Дистанция с которой можно продолжить комбо")]
	public float DIST_TO_HIT_MELEE_CONTINUE_COMBO = 1.8f;

	// Token: 0x04001E4E RID: 7758
	[GAttribute4("Дистанция с которой нужно остановить спринт")]
	public float DIST_TO_STOP_SPRINT_MELEE = 2.4f;

	// Token: 0x04001E4F RID: 7759
	[GAttribute4("Переодичность удара")]
	public float TRY_HIT_PERIOD_MELEE = 0.5f;

	// Token: 0x04001E50 RID: 7760
	[GAttribute4("насколько блокировать стрельбу когда ложишься")]
	public float BLOCK_PERIOD_WHEN_LAY = 1.25f;

	// Token: 0x04001E51 RID: 7761
	[GAttribute4("как часто может менять оружие в руках")]
	public float CHANGE_WEAPON_PERIOD = 1f;

	// Token: 0x04001E52 RID: 7762
	[GAttribute4("флаг для комбо атак в OneMeleeAttackNode")]
	public bool USE_MELEE_COMBOS;

	// Token: 0x04001E53 RID: 7763
	[GAttribute4("Время перезарядки мили удара в ноде OneHitNode")]
	public float MELEE_RESET_HIT_TIME = 0.5f;

	// Token: 0x04001E54 RID: 7764
	[GAttribute4("Дистанция, ближе которой бот не пытается подойти в мили ноде")]
	public float MELEE_STOP_MOVE_DISTANCE;

	// Token: 0x04001E55 RID: 7765
	[GAttribute4("100% - оружие ломается как у обычных игроков, 50% - в 2 раза реже, 0 - никогда")]
	public int VALIDATE_MALFUNCTION_CHANCE = 100;

	// Token: 0x04001E56 RID: 7766
	[GAttribute4("шанс чинить оружие сразу в момент поломки, не убегая в укрытие. Если не срабатывает - бот сначала прячется, только потом чинит")]
	public int REPAIR_MALFUNCTION_IMMEDIATE_CHANCE = 25;

	// Token: 0x04001E57 RID: 7767
	[GAttribute4("время в секундах между перехода в ноду малфанкшена и осмотром оружия")]
	public float DELAY_BEFORE_EXAMINE_MALFUNCTION = 1f;

	// Token: 0x04001E58 RID: 7768
	[GAttribute4("время в секундах между осмотром оружия и непосредственно починкой")]
	public float DELAY_BEFORE_FIX_MALFUNCTION = 1.5f;

	// Token: 0x04001E59 RID: 7769
	[GAttribute4("Бот попытается сменить оружие вместо перезарядки в бою")]
	public bool TRY_CHANGE_WEAPON_INSTEAD_RELOAD;

	// Token: 0x04001E5A RID: 7770
	[GAttribute4("Милишная атака делает зиг заг")]
	public bool MELEE_ATTACK_ZIG_ZAG;

	// Token: 0x04001E5B RID: 7771
	[GAttribute4("Минимальная дистанция до противника когда бот попытается сменить оружие вместо перезарядки в бою")]
	public float MIN_DIST_TO_ENEMY_TO_CHANGE_WEAPON_INSTEAD_RELOAD = 30f;

	// Token: 0x04001E5C RID: 7772
	[GAttribute4("Шанс сменить оружие вместо перезарядки в бою")]
	public float CHANCE_TO_CHANGE_WEAPON_INSTEAD_RELOAD = 60f;

	// Token: 0x04001E5D RID: 7773
	[GAttribute4("Шанс сменить оружие вместо перезарядки в бою когда у противника нет шлема")]
	public float CHANCE_TO_CHANGE_WEAPON_INSTEAD_RELOAD_ENEMY_WITHOUT_HELM = 90f;

	// Token: 0x04001E5E RID: 7774
	[GAttribute4("дистанция для остановки перед рукопашной атакой (положительная == промежать за спину игрока)")]
	public float MELEE_STOP_DIST = 0.3f;

	// Token: 0x04001E5F RID: 7775
	[GAttribute4("Блокировка стиринга ботгов (создавалась для БТРа)")]
	public bool BLOCK_STEERING;

	// Token: 0x04001E60 RID: 7776
	[GAttribute4("Блокировка стиринга ботгов (создавалась для БТРа)")]
	public bool USE_BTR_CANSHOOT;

	// Token: 0x04001E61 RID: 7777
	[GAttribute4("Дистанция, на которой используется AssaultEnemyFarLayer для всех пушек")]
	public float FAR_DISTANCE_ALL_WEAPONS = 100f;

	// Token: 0x04001E62 RID: 7778
	[GAttribute4("Дистанция, на которой используется AssaultEnemyFarLayer для пистолетов")]
	public float FAR_DISTANCE_PISTOLS = 30f;

	// Token: 0x04001E63 RID: 7779
	[GAttribute4("Дистанция, на которой используется AssaultEnemyFarLayer для дробовиков")]
	public float FAR_DISTANCE_SHOTGUNS = 30f;

	// Token: 0x04001E64 RID: 7780
	[GAttribute4("Длительность замечения противника, после которой бот в AssaultEnemyFarLayer будет менять позицию")]
	public float FAR_DIST_EYE_CONTACT_TIME_TO_CHANGE_COVER = 5f;

	// Token: 0x04001E65 RID: 7781
	[GAttribute4("меняет ли бот оружие на основное во время патруля")]
	public bool CHANGE_TO_MAIN_WEAPON_WHEN_PATROL;

	// Token: 0x04001E66 RID: 7782
	[GAttribute4("")]
	public float SHOOT_IMMEDIATELY_DIST = 25f;

	// Token: 0x04001E67 RID: 7783
	public bool CAN_STOP_SHOOT_CAUSE_ANIMATOR;

	// Token: 0x04001E68 RID: 7784
	public bool TRY_CHANGE_WEAPON_WHEN_RELOAD = true;

	// Token: 0x04001E69 RID: 7785
	public bool CHANGE_TO_MAIN_WHEN_SUPPORT_NO_AMMO = true;

	// Token: 0x04001E6A RID: 7786
	public float LAST_SEEN_TIME_TO_START_SUPPRESS_STATIONARY_AGS = 20f;

	// Token: 0x04001E6B RID: 7787
	public float STATIONARY_GRENADE_MIN_DIST_TO_TAKE = 20f;

	// Token: 0x04001E6C RID: 7788
	public double STATIONARY_SIMPLE_MIN_DIST_TO_TAKE = 5.0;

	// Token: 0x04001E6D RID: 7789
	public bool NO_OFFSET_SHOOTING_FROM_PLAYER;

	// Token: 0x04001E6E RID: 7790
	public bool ALTERNATIVE_KNIFE_KICK;

	// Token: 0x04001E6F RID: 7791
	[GAttribute4("дистанция с которой бот выключает авто огонь")]
	public float DITANCE_TO_OFF_AUTO_FIRE = -1f;

	// Token: 0x04001E70 RID: 7792
	[GAttribute4("дистанция с которой бот может включать авто огонь")]
	public float DITANCE_TO_ON_AUTO_FIRE = 50f;

	// Token: 0x04001E71 RID: 7793
	[GAttribute4("дистанция с которой бот не промахиваеться")]
	public float MISS_ON_CRITICAL_DIST = 3f;

	// Token: 0x04001E72 RID: 7794
	[GAttribute4("Бот промахиваеться после спринта")]
	public bool MISS_AFTER_SPRINT;

	// Token: 0x04001E73 RID: 7795
	[GAttribute4("Бот промахиваеться в голову")]
	public bool MISS_TO_HEAD;

	// Token: 0x04001E74 RID: 7796
	[GAttribute4("Бот промахиваеться во время движения")]
	public bool MISS_ON_MOVE;

	// Token: 0x04001E75 RID: 7797
	[GAttribute4("Бот промахиваеться во время анимаций перехода")]
	public bool MISS_ON_TRANSITION;
}
