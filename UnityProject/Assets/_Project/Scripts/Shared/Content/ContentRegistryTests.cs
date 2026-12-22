using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using PrimalWildHunt.Shared.Content;
using UnityEngine;

namespace PrimalWildHunt.Tests.EditMode
{
    public sealed class ContentRegistryTests
    {
        private readonly List<Object> _createdAssets = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _createdAssets.Count - 1; i >= 0; i--)
            {
                if (_createdAssets[i] != null)
                    Object.DestroyImmediate(_createdAssets[i]);
            }
            _createdAssets.Clear();
        }

        [Test]
        public void RegisterPack_And_TryGet_FindsParasaurolophusAndStoneAxe()
        {
            ContentPack pack = CreatePack(
                "pack.base_game",
                new[]
                {
                    CreateCreature("creature.parasaurolophus", "Parasaurolophus", isTameable: true, isAggressive: false, baseHealth: 180f),
                    CreateCreature("creature.raptor", "Raptor", isTameable: false, isAggressive: true, baseHealth: 110f)
                },
                new[]
                {
                    CreateItem("item.stone_axe", "Stone Axe", maxStack: 1),
                    CreateItem("item.raw_meat", "Raw Meat", maxStack: 20)
                });

            var registry = new ContentRegistry();
            bool ok = registry.RegisterPack(pack, out List<string> errors);

            Assert.IsTrue(ok, string.Join("\n", errors));
            Assert.IsEmpty(errors);
            Assert.AreEqual(4, registry.Count);

            Assert.IsTrue(registry.TryGet("creature.parasaurolophus", out CreatureDefinitionDto parasaur));
            Assert.AreEqual("Parasaurolophus", parasaur.displayName);
            Assert.IsTrue(parasaur.isTameable);
            Assert.IsFalse(parasaur.isAggressive);

            Assert.IsTrue(registry.TryGet("item.stone_axe", out ItemDefinitionDto stoneAxe));
            Assert.AreEqual("Stone Axe", stoneAxe.displayName);
            Assert.AreEqual(1, stoneAxe.maxStack);

            // Wrong-type guard: creature ID should not resolve as an Item DTO
            Assert.IsFalse(registry.TryGet("creature.parasaurolophus", out ItemDefinitionDto wrongType));
            Assert.IsNull(wrongType);
        }

        [Test]
        public void RegisterPack_RejectsDuplicateIds_AcrossPacks()
        {
            ContentPack firstPack = CreatePack(
                "pack.base_creatures",
                new[]
                {
                    CreateCreature("creature.parasaurolophus", "Parasaurolophus", true, false, 180f)
                },
                new[]
                {
                    CreateItem("item.stone_axe", "Stone Axe", 1)
                });

            ContentPack duplicatePack = CreatePack(
                "pack.expansion_duplicates",
                new[]
                {
                    CreateCreature("creature.parasaurolophus", "Duplicate Parasaur", true, false, 200f)
                },
                new[]
                {
                    CreateItem("item.stone_axe", "Duplicate Axe", 1)
                });

            var registry = new ContentRegistry();
            Assert.IsTrue(registry.RegisterPack(firstPack, out List<string> firstErrors));
            Assert.IsEmpty(firstErrors);

            bool secondOk = registry.RegisterPack(duplicatePack, out List<string> secondErrors);

            Assert.IsFalse(secondOk);
            Assert.AreEqual(2, secondErrors.Count);
            Assert.AreEqual(2, registry.Count);
            Assert.IsTrue(secondErrors[0].Contains("creature.parasaurolophus"));
            Assert.IsTrue(secondErrors[1].Contains("item.stone_axe"));
        }

        private ContentPack CreatePack(
            string packId,
            CreatureDefinitionDto[] creatures,
            ItemDefinitionDto[] items)
        {
            var pack = ScriptableObject.CreateInstance<ContentPack>();
            _createdAssets.Add(pack);

            SetPrivateField(pack, "packId", packId);
            SetPrivateField(pack, "creatures", new List<CreatureDefinitionDto>(creatures));
            SetPrivateField(pack, "items", new List<ItemDefinitionDto>(items));
            return pack;
        }

        private static CreatureDefinitionDto CreateCreature(
            string id,
            string displayName,
            bool isTameable,
            bool isAggressive,
            float baseHealth)
        {
            return new CreatureDefinitionDto
            {
                id = id,
                displayName = displayName,
                isTameable = isTameable,
                isAggressive = isAggressive,
                baseHealth = baseHealth
            };
        }

        private static ItemDefinitionDto CreateItem(string id, string displayName, int maxStack)
        {
            return new ItemDefinitionDto
            {
                id = id,
                displayName = displayName,
                maxStack = maxStack
            };
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsNotNull(field, $"Missing serialized field '{fieldName}' on {target.GetType().Name}.");
            field.SetValue(target, value);
        }
    }
}