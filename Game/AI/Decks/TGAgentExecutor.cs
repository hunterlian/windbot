using System;
using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;
using WindBot.Game;
using WindBot.Game.AI;

namespace WindBot.Game.AI.Decks
{
    [Deck("TGAgent", "AI_TGAgent", "Normal")]
    public class TGAgentExecutor : DefaultExecutor
    {
        public class CardId
        {
            public const int TheAgentOfMysteryEarth = 91188343;
            public const int TheAgentOfCreationVenus = 64734921;
            public const int MysticalShineBall = 39552864;
            public const int MasterHyperion = 55794644;
            public const int BlackLusterSoldierEnvoy = 72989439;
            public const int TGStriker = 1315120;
            public const int GorzTheEmissaryOfDarkness = 44330098;
            public const int CardcarD = 45812361;
            public const int TGWarwolf = 293542;
            public const int Sangan = 26202165;
            public const int EffectVeiler = 97268402;

            public const int HeavyStorm = 19613556;
            public const int MonsterReborn = 83764718;
            public const int BookOfMoon = 14087893;
            public const int MindControl = 37520316;
            public const int NightBeam = 89882100;
            public const int MysticalSpaceTyphoon = 5318639;
            public const int PotOfDuality = 98645731;

            public const int SolemnJudgment = 41420027;
            public const int TorrentialTribute = 53582587;
            public const int SolemnWarning = 84749824;
            public const int CompulsoryEvacuationDevice = 94192409;

            public const int TGHyperLibrarian = 90953320;
            public const int BrionacDragonOfTheIceBarrier = 50321796;
            public const int ScrapDragon = 76774528;
            public const int GachiGachiGantetsu = 10002346;
            public const int AllyOfJusticeCatastor = 26593852;
            public const int DaigustoPhoenix = 2766877;
            public const int LeviairTheSeaDragon = 95992081;
            public const int Number17LeviathanDragon = 69610924;
            public const int StardustDragon = 44508094;
            public const int WindUpZenmaines = 78156759;
            public const int BlackRoseDragon = 73580471;
            public const int ArmoryArm = 29071332;
            public const int GaiaKnightTheForceOfEarth = 97204936;
            public const int MagicalAndroid = 43385557;
            public const int MistWurm = 27315304;
        }

        private static readonly int[] AgentMonsters =
        {
            CardId.TheAgentOfMysteryEarth,
            CardId.TheAgentOfCreationVenus
        };

        private static readonly int[] LightCostPriority =
        {
            CardId.MysticalShineBall,
            CardId.EffectVeiler,
            CardId.TheAgentOfMysteryEarth,
            CardId.TheAgentOfCreationVenus
        };

        private static readonly int[] DarkCostPriority =
        {
            CardId.Sangan,
            CardId.TGWarwolf,
            CardId.GorzTheEmissaryOfDarkness
        };

        public TGAgentExecutor(GameAI ai, Duel duel)
            : base(ai, duel)
        {
            // Reactive cards are only offered while their activation is legal.
            AddExecutor(ExecutorType.Activate, CardId.EffectVeiler, DefaultEffectVeiler);
            AddExecutor(ExecutorType.Activate, CardId.SolemnJudgment, DefaultSolemnJudgment);
            AddExecutor(ExecutorType.Activate, CardId.SolemnWarning, DefaultSolemnWarning);
            AddExecutor(ExecutorType.Activate, CardId.TorrentialTribute, DefaultTorrentialTribute);
            AddExecutor(ExecutorType.Activate, CardId.CompulsoryEvacuationDevice, DefaultCompulsoryEvacuationDevice);
            AddExecutor(ExecutorType.Activate, CardId.GorzTheEmissaryOfDarkness, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.TGWarwolf, TGWarwolfEffect);

            // Clear interaction before committing monsters, then use draw and revival spells.
            AddExecutor(ExecutorType.Activate, CardId.HeavyStorm, DefaultHeavyStorm);
            AddExecutor(ExecutorType.Activate, CardId.NightBeam, NightBeamEffect);
            AddExecutor(ExecutorType.Activate, CardId.MysticalSpaceTyphoon, DefaultMysticalSpaceTyphoon);
            AddExecutor(ExecutorType.Activate, CardId.MonsterReborn, MonsterRebornEffect);
            AddExecutor(ExecutorType.Activate, CardId.MindControl, MindControlEffect);
            AddExecutor(ExecutorType.Activate, CardId.BookOfMoon, DefaultBookOfMoon);
            AddExecutor(ExecutorType.Activate, CardId.PotOfDuality, PotOfDualityEffect);

            // Inherent and hand Special Summons.
            AddExecutor(ExecutorType.SpSummon, CardId.TGStriker, TGStrikerSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.MasterHyperion, MasterHyperionSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackLusterSoldierEnvoy, BlackLusterSoldierSummon);

            // Main engine effects.
            AddExecutor(ExecutorType.Activate, CardId.TheAgentOfMysteryEarth, EarthEffect);
            AddExecutor(ExecutorType.Activate, CardId.TheAgentOfCreationVenus, VenusEffect);
            AddExecutor(ExecutorType.Activate, CardId.MasterHyperion, MasterHyperionEffect);
            AddExecutor(ExecutorType.Activate, CardId.BlackLusterSoldierEnvoy, BlackLusterSoldierEffect);
            AddExecutor(ExecutorType.Activate, CardId.CardcarD, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.Sangan, SanganEffect);

            // Extra Deck effects.
            AddExecutor(ExecutorType.Activate, CardId.TGHyperLibrarian, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.BrionacDragonOfTheIceBarrier, BrionacEffect);
            AddExecutor(ExecutorType.Activate, CardId.ScrapDragon, ScrapDragonEffect);
            AddExecutor(ExecutorType.Activate, CardId.AllyOfJusticeCatastor, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.GachiGachiGantetsu, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.DaigustoPhoenix, DaigustoPhoenixEffect);
            AddExecutor(ExecutorType.Activate, CardId.LeviairTheSeaDragon, LeviairEffect);
            AddExecutor(ExecutorType.Activate, CardId.Number17LeviathanDragon, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.StardustDragon, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.WindUpZenmaines, WindUpZenmainesEffect);
            AddExecutor(ExecutorType.Activate, CardId.BlackRoseDragon, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.ArmoryArm, ArmoryArmEffect);
            AddExecutor(ExecutorType.Activate, CardId.MagicalAndroid, AlwaysActivate);
            AddExecutor(ExecutorType.Activate, CardId.MistWurm, MistWurmEffect);

            // Summon the best currently legal Extra Deck monster.
            AddExecutor(ExecutorType.SpSummon, CardId.MistWurm, MistWurmSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.ScrapDragon, ScrapDragonSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.StardustDragon);
            AddExecutor(ExecutorType.SpSummon, CardId.BlackRoseDragon, BlackRoseDragonSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.BrionacDragonOfTheIceBarrier, BrionacSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.GaiaKnightTheForceOfEarth);
            AddExecutor(ExecutorType.SpSummon, CardId.TGHyperLibrarian, TGHyperLibrarianSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.AllyOfJusticeCatastor, CatastorSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.MagicalAndroid);
            AddExecutor(ExecutorType.SpSummon, CardId.ArmoryArm);
            AddExecutor(ExecutorType.SpSummon, CardId.DaigustoPhoenix, DaigustoPhoenixSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.GachiGachiGantetsu, GachiGachiSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.LeviairTheSeaDragon, LeviairSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.WindUpZenmaines, ZenmainesSummon);
            AddExecutor(ExecutorType.SpSummon, CardId.Number17LeviathanDragon);

            // Normal Summon priorities: Venus combo, Earth search, then Cardcar D or utility bodies.
            AddExecutor(ExecutorType.Summon, CardId.TheAgentOfCreationVenus, VenusSummon);
            AddExecutor(ExecutorType.Summon, CardId.TheAgentOfMysteryEarth, EarthSummon);
            AddExecutor(ExecutorType.Summon, CardId.CardcarD, CardcarDSummon);
            AddExecutor(ExecutorType.SummonOrSet, CardId.TGWarwolf, DefaultMonsterSummon);
            AddExecutor(ExecutorType.SummonOrSet, CardId.TGStriker, DefaultMonsterSummon);
            AddExecutor(ExecutorType.SummonOrSet, CardId.MysticalShineBall, DefaultMonsterSummon);
            AddExecutor(ExecutorType.MonsterSet, CardId.Sangan);
            AddExecutor(ExecutorType.SummonOrSet, CardId.EffectVeiler, DefaultMonsterSummon);

            AddExecutor(ExecutorType.SpellSet, DefaultSpellSet);
            AddExecutor(ExecutorType.Repos, DefaultMonsterRepos);
        }

        public override bool OnSelectHand()
        {
            return true;
        }

        public override IList<ClientCard> OnSelectCard(
            IList<ClientCard> cards, int min, int max, int hint, bool cancelable)
        {
            ChainInfo chain = Duel.GetCurrentSolvingChainInfo();
            if (chain != null && chain.ActivatePlayer == 0)
            {
                if (chain.IsActivateCode(CardId.TheAgentOfMysteryEarth) && hint == HintMsg.AddToHand)
                    return SelectByPriority(cards, min, max,
                        CardId.TheAgentOfCreationVenus,
                        CardId.TheAgentOfMysteryEarth);

                if (chain.IsActivateCode(CardId.TheAgentOfCreationVenus) && hint == HintMsg.SpSummon)
                    return SelectByPriority(cards, min, max, CardId.MysticalShineBall);

                if (chain.IsActivateCode(CardId.Sangan) && hint == HintMsg.AddToHand)
                    return SelectByPriority(cards, min, max,
                        CardId.TheAgentOfMysteryEarth,
                        CardId.EffectVeiler,
                        CardId.TGStriker,
                        CardId.TGWarwolf,
                        CardId.CardcarD);

                if (chain.IsActivateCode(CardId.PotOfDuality) && hint == HintMsg.AddToHand)
                    return SelectByPriority(cards, min, max,
                        CardId.TheAgentOfCreationVenus,
                        CardId.TheAgentOfMysteryEarth,
                        CardId.MasterHyperion,
                        CardId.BlackLusterSoldierEnvoy,
                        CardId.EffectVeiler,
                        CardId.SolemnWarning,
                        CardId.TorrentialTribute,
                        CardId.CompulsoryEvacuationDevice,
                        CardId.MysticalSpaceTyphoon,
                        CardId.CardcarD);

                if (chain.IsActivateCode(CardId.LeviairTheSeaDragon) && hint == HintMsg.SpSummon)
                    return SelectByPriority(cards, min, max,
                        CardId.TheAgentOfMysteryEarth,
                        CardId.TheAgentOfCreationVenus,
                        CardId.TGStriker,
                        CardId.TGWarwolf);
            }

            return base.OnSelectCard(cards, min, max, hint, cancelable);
        }

        private IList<ClientCard> SelectByPriority(
            IList<ClientCard> cards, int min, int max, params int[] priorities)
        {
            List<ClientCard> result = new List<ClientCard>();
            foreach (int id in priorities)
            {
                ClientCard selected = cards.FirstOrDefault(card =>
                    card.IsCode(id) && !result.Contains(card));
                if (selected != null)
                    result.Add(selected);
                if (result.Count >= max)
                    return result;
            }

            foreach (ClientCard card in cards)
            {
                if (!result.Contains(card))
                    result.Add(card);
                if (result.Count >= Math.Max(min, 1))
                    break;
            }
            return result;
        }

        private bool AlwaysActivate()
        {
            return true;
        }

        private bool TGWarwolfEffect()
        {
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private bool TGStrikerSummon()
        {
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return Bot.GetMonsterCount() == 0 && Enemy.GetMonsterCount() > 0;
        }

        private bool VenusSummon()
        {
            return HasShineBallForVenus();
        }

        private bool EarthSummon()
        {
            return !Bot.HasInHand(CardId.TheAgentOfCreationVenus) || !HasShineBallForVenus();
        }

        private bool CardcarDSummon()
        {
            if (Bot.GetMonsterCount() != 0)
                return false;
            if (Bot.HasInHand(CardId.TheAgentOfCreationVenus) && HasShineBallForVenus())
                return false;
            if (Bot.HasInHand(CardId.TheAgentOfMysteryEarth))
                return false;
            return true;
        }

        private bool HasShineBallForVenus()
        {
            return Bot.HasInDeck(CardId.MysticalShineBall) ||
                Bot.HasInHand(CardId.MysticalShineBall);
        }

        private bool EarthEffect()
        {
            AI.SelectCard(
                CardId.TheAgentOfCreationVenus,
                CardId.TheAgentOfMysteryEarth);
            return true;
        }

        private bool VenusEffect()
        {
            if (!HasShineBallForVenus() || Bot.GetMonsterCount() >= 5 || Bot.LifePoints <= 500)
                return false;
            AI.SelectCard(CardId.MysticalShineBall);
            AI.SelectPosition(CardPosition.FaceUpDefence);
            return true;
        }

        private ClientCard GetAgentBanishCost()
        {
            IEnumerable<ClientCard> candidates = Bot.Graveyard
                .Concat(Bot.Hand)
                .Concat(Bot.GetMonsters())
                .Where(card => card.IsCode(AgentMonsters));

            if (HasShineBallForVenus())
                candidates = candidates.Where(card =>
                    !(card.Location == CardLocation.MonsterZone &&
                      card.IsCode(CardId.TheAgentOfCreationVenus)));

            return candidates
                .OrderBy(card => card.Location == CardLocation.Grave ? 0 :
                    card.Location == CardLocation.Hand ? 1 : 2)
                .ThenBy(card => card.IsCode(CardId.TheAgentOfMysteryEarth) ? 0 : 1)
                .FirstOrDefault();
        }

        private bool MasterHyperionSummon()
        {
            ClientCard cost = GetAgentBanishCost();
            if (cost == null)
                return false;
            AI.SelectCard(cost);
            return true;
        }

        private bool MasterHyperionEffect()
        {
            ClientCard cost = SelectGraveyardByPriority(LightCostPriority);
            ClientCard target = GetBestEnemyCard();
            if (cost == null || target == null)
                return false;

            AI.SelectCard(cost);
            AI.SelectNextCard(target);
            return true;
        }

        private bool BlackLusterSoldierSummon()
        {
            ClientCard light = SelectGraveyardByPriority(LightCostPriority);
            ClientCard dark = SelectGraveyardByPriority(DarkCostPriority);
            if (light == null || dark == null)
                return false;

            AI.SelectCard(new List<ClientCard> { light, dark });
            return true;
        }

        private bool BlackLusterSoldierEffect()
        {
            if (ActivateDescription != Util.GetStringId(CardId.BlackLusterSoldierEnvoy, 0))
                return true;

            ClientCard target = Enemy.GetMonsters()
                .Where(card => card.IsFaceup() && !card.IsShouldNotBeTarget())
                .OrderByDescending(card => card.GetDefensePower())
                .FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private ClientCard SelectGraveyardByPriority(params int[] priorities)
        {
            foreach (int id in priorities)
            {
                ClientCard card = Bot.Graveyard.FirstOrDefault(candidate => candidate.IsCode(id));
                if (card != null)
                    return card;
            }
            return null;
        }

        private bool SanganEffect()
        {
            AI.SelectCard(
                CardId.TheAgentOfMysteryEarth,
                CardId.EffectVeiler,
                CardId.TGStriker,
                CardId.TGWarwolf,
                CardId.CardcarD);
            return true;
        }

        private bool NightBeamEffect()
        {
            ClientCard target = Enemy.GetSpells().FirstOrDefault(card => card.IsFacedown());
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool MonsterRebornEffect()
        {
            ClientCard target = Bot.Graveyard
                .Concat(Enemy.Graveyard)
                .Where(card => card.IsMonster() && card.IsCanRevive())
                .OrderByDescending(card => card.Attack)
                .FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool MindControlEffect()
        {
            ClientCard target = Util.GetProblematicEnemyMonster(0, true) ??
                Enemy.GetMonsters()
                    .Where(card => card.IsFaceup() && !card.IsShouldNotBeTarget())
                    .OrderByDescending(card => card.GetDefensePower())
                    .FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool PotOfDualityEffect()
        {
            if (Bot.GetMonsterCount() > 0)
                return false;
            return !Bot.HasInHand(CardId.TheAgentOfCreationVenus) &&
                !Bot.HasInHand(CardId.MasterHyperion) &&
                !Bot.HasInHand(CardId.BlackLusterSoldierEnvoy);
        }

        private ClientCard GetBestEnemyCard()
        {
            ClientCard monster = Util.GetProblematicEnemyMonster(0, true);
            if (monster != null)
                return monster;

            ClientCard spell = Util.GetBestEnemySpell(true);
            if (spell != null)
                return spell;

            return Enemy.GetMonsters()
                .OrderByDescending(card => card.GetDefensePower())
                .FirstOrDefault() ?? Enemy.GetSpells().FirstOrDefault();
        }

        private bool MistWurmSummon()
        {
            return Enemy.GetFieldCount() >= 2;
        }

        private bool MistWurmEffect()
        {
            List<ClientCard> targets = Enemy.GetMonsters()
                .Concat(Enemy.GetSpells())
                .Where(card => !card.IsShouldNotBeTarget())
                .OrderByDescending(card => card.IsFaceup())
                .ThenByDescending(card => card.GetDefensePower())
                .Take(3)
                .ToList();
            if (targets.Count == 0)
                return false;
            AI.SelectCard(targets);
            return true;
        }

        private bool ScrapDragonSummon()
        {
            return Enemy.GetFieldCount() > 0 && GetScrapDragonOwnTarget() != null;
        }

        private bool ScrapDragonEffect()
        {
            ClientCard own = GetScrapDragonOwnTarget();
            ClientCard enemy = GetBestEnemyCard();
            if (own == null || enemy == null)
                return false;
            AI.SelectCard(own);
            AI.SelectNextCard(enemy);
            return true;
        }

        private ClientCard GetScrapDragonOwnTarget()
        {
            ClientCard spell = Bot.GetSpells().FirstOrDefault(card => card.IsFacedown());
            if (spell != null)
                return spell;
            return Bot.GetMonsters()
                .Where(card => card != Card && card.Attack <= 500)
                .OrderBy(card => card.Attack)
                .FirstOrDefault();
        }

        private bool BlackRoseDragonSummon()
        {
            return Enemy.GetFieldCount() >= Bot.GetFieldCount() + 2;
        }

        private bool BrionacSummon()
        {
            return Enemy.GetFieldCount() > 0 && Bot.Hand.Count > 1;
        }

        private bool BrionacEffect()
        {
            ClientCard target = GetBestEnemyCard();
            ClientCard discard = Bot.Hand
                .Where(card => card != Card)
                .OrderBy(card => GetDiscardPriority(card))
                .FirstOrDefault();
            if (target == null || discard == null)
                return false;
            AI.SelectCard(discard);
            AI.SelectNextCard(target);
            return true;
        }

        private int GetDiscardPriority(ClientCard card)
        {
            if (card.IsCode(CardId.MysticalShineBall)) return 0;
            if (card.IsCode(CardId.CardcarD, CardId.TGWarwolf)) return 1;
            if (card.IsCode(CardId.TheAgentOfMysteryEarth, CardId.EffectVeiler)) return 2;
            if (card.IsSpell() || card.IsTrap()) return 3;
            return 4;
        }

        private bool TGHyperLibrarianSummon()
        {
            return Bot.GetMonsters().Any(card => card.IsMonster() && !card.HasType(CardType.Tuner));
        }

        private bool CatastorSummon()
        {
            return Enemy.GetMonsterCount() > 0;
        }

        private bool DaigustoPhoenixSummon()
        {
            if (Enemy.GetMonsterCount() != 0)
                return false;
            int currentAttack = Bot.GetMonsters().Sum(card => Math.Max(card.Attack, 0));
            return currentAttack + 2000 >= Enemy.LifePoints;
        }

        private bool DaigustoPhoenixEffect()
        {
            AI.SelectCard(Card);
            return true;
        }

        private bool GachiGachiSummon()
        {
            return Enemy.GetMonsterCount() > 0 || Duel.Turn <= 1;
        }

        private bool LeviairSummon()
        {
            return Bot.Banished.Any(card => card.IsMonster() && card.Level <= 4);
        }

        private bool LeviairEffect()
        {
            ClientCard target = Bot.Banished
                .Where(card => card.IsMonster() && card.Level <= 4)
                .OrderBy(card => card.IsCode(CardId.TheAgentOfMysteryEarth) ? 0 :
                    card.IsCode(CardId.TheAgentOfCreationVenus) ? 1 : 2)
                .FirstOrDefault();
            if (target == null)
                return false;
            AI.SelectCard(target);
            return true;
        }

        private bool ZenmainesSummon()
        {
            int bestBotAttack = Bot.GetMonsters().Count == 0 ? 0 :
                Bot.GetMonsters().Max(card => card.Attack);
            return Enemy.GetMonsters().Any(card => card.GetDefensePower() >= bestBotAttack);
        }

        private bool WindUpZenmainesEffect()
        {
            if (Duel.Phase == DuelPhase.End)
            {
                ClientCard target = GetBestEnemyCard();
                if (target != null)
                    AI.SelectCard(target);
            }
            return true;
        }

        private bool ArmoryArmEffect()
        {
            ClientCard target = Bot.GetMonsters()
                .Where(card => card != Card && card.IsFaceup())
                .OrderByDescending(card => card.Attack)
                .FirstOrDefault();
            if (target != null)
                AI.SelectCard(target);
            return true;
        }
    }
}
