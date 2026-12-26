// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Bootcamp : ModuleRules
{
	public Bootcamp(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Bootcamp",
			"Bootcamp/Variant_Platforming",
			"Bootcamp/Variant_Platforming/Animation",
			"Bootcamp/Variant_Combat",
			"Bootcamp/Variant_Combat/AI",
			"Bootcamp/Variant_Combat/Animation",
			"Bootcamp/Variant_Combat/Gameplay",
			"Bootcamp/Variant_Combat/Interfaces",
			"Bootcamp/Variant_Combat/UI",
			"Bootcamp/Variant_SideScrolling",
			"Bootcamp/Variant_SideScrolling/AI",
			"Bootcamp/Variant_SideScrolling/Gameplay",
			"Bootcamp/Variant_SideScrolling/Interfaces",
			"Bootcamp/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
