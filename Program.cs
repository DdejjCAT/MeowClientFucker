using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(/*Could not decode attribute arguments.*/)]
[assembly: TargetFramework(".NETCoreApp,Version=v8.0", FrameworkDisplayName = ".NET 8.0")]
[assembly: AssemblyCompany("MeowClientFucker")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyProduct("MeowClientFucker")]
[assembly: AssemblyTitle("Meow Client Fucker")]
[assembly: TargetPlatform("Windows7.0")]
[assembly: SupportedOSPlatform("Windows7.0")]
[assembly: AssemblyVersion("1.0.0.0")]
[module: RefSafetyRules(11)]
namespace MeowClientFucker;

internal static class C
{
	public static void W(ConsoleColor P_0, string P_1, bool P_2 = true)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Console.ForegroundColor = P_0;
		if (P_2)
		{
			Console.WriteLine(P_1);
		}
		else
		{
			Console.Write(P_1);
		}
		Console.ResetColor();
	}
}
internal enum ScanMode
{
	Javaw,
	DnsCache,
	Both
}
internal class ClientDef
{
	public string Name;

	public ConsoleColor Color;

	public ConsoleColor StringColor = (ConsoleColor)15;

	public ScanMode Mode;

	public string[] JavawStrings;

	public string[] DnsStrings;
}
internal class Program
{
	private struct SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX
	{
		public nint Object;

		public nint UniqueProcessId;

		public nint HandleValue;

		public uint GrantedAccess;

		public ushort CreatorBackTraceIndex;

		public ushort ObjectTypeIndex;

		public uint HandleAttributes;

		public uint Reserved;
	}

	private struct UNICODE_STRING
	{
		public ushort Length;

		public ushort MaximumLength;

		public nint Buffer;
	}

	[StructLayout((LayoutKind)0, CharSet = (CharSet)3)]
	private struct DNS_CACHE_ENTRY
	{
		public nint pNext;

		[MarshalAs((UnmanagedType)21)]
		public string pszName;

		public ushort wType;

		public ushort wDataLength;

		public int dwFlags;
	}

	private struct MBI
	{
		public nint BaseAddress;

		public nint AllocationBase;

		public uint AllocationProtect;

		public nint RegionSize;

		public uint State;

		public uint Protect;

		public uint Type;
	}

	private class AhoCorasick
	{
		private class Node
		{
			public int[] Ch = new int[256];

			public int Fail;

			public List<int> PatternIds = new List<int>();

			public Node()
			{
				System.Array.Fill<int>(Ch, -1);
			}
		}

		private readonly List<Node> _nodes = new List<Node>();

		public AhoCorasick()
		{
			_nodes.Add(new Node());
		}

		public void Add(byte[] P_0, int P_1)
		{
			int num = 0;
			foreach (byte b in P_0)
			{
				if (_nodes[num].Ch[b] == -1)
				{
					_nodes[num].Ch[b] = _nodes.Count;
					_nodes.Add(new Node());
				}
				num = _nodes[num].Ch[b];
			}
			_nodes[num].PatternIds.Add(P_1);
		}

		public void Build()
		{
			Queue<int> val = new Queue<int>();
			for (int i = 0; i < 256; i++)
			{
				int num = _nodes[0].Ch[i];
				if (num == -1)
				{
					_nodes[0].Ch[i] = 0;
					continue;
				}
				_nodes[num].Fail = 0;
				val.Enqueue(num);
			}
			while (val.Count > 0)
			{
				int num2 = val.Dequeue();
				for (int j = 0; j < 256; j++)
				{
					int num3 = _nodes[num2].Ch[j];
					if (num3 == -1)
					{
						_nodes[num2].Ch[j] = _nodes[_nodes[num2].Fail].Ch[j];
						continue;
					}
					_nodes[num3].Fail = _nodes[_nodes[num2].Fail].Ch[j];
					val.Enqueue(num3);
				}
			}
		}

		public List<ValueTuple<int, int>> Search(byte[] P_0, int P_1)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			List<ValueTuple<int, int>> val = new List<ValueTuple<int, int>>();
			int num = 0;
			for (int i = 0; i < P_1; i++)
			{
				num = _nodes[num].Ch[P_0[i]];
				for (int num2 = num; num2 != 0; num2 = _nodes[num2].Fail)
				{
					List<int> patternIds = _nodes[num2].PatternIds;
					for (int j = 0; j < patternIds.Count; j++)
					{
						val.Add(new ValueTuple<int, int>(patternIds[j], i));
					}
				}
			}
			return val;
		}
	}

	private static int _pbLine = -1;

	private static bool _pbDone = false;

	private static string _logContextBlobCache = null;

	private static bool _logContextLoaded = false;

	private static string _logContextPathUsed = null;

	private static readonly string[] VanillaPackages = new string[22]
	{
		"net.minecraft.", "com.mojang.", "javax.", "java.", "org.objectweb.", "com.google.", "org.apache.", "io.netty.", "org.luaj.", "javassist.",
		"org.apache.logging.", "org.apache.commons.", "sun.", "jdk.", "oracle.", "com.sun.", "org.lwjgl.", "org.slf4j.", "org.apache.maven.", "org.fusesource.",
		"org.eclipse.", "org.codehaus."
	};

	private static readonly ClientDef[] Clients = new ClientDef[363]
	{
		new ClientDef
		{
			Name = "Novoware Client",
			Color = (ConsoleColor)5,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "auth.nuvow@re" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Vape Client",
			Color = (ConsoleColor)9,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[3] { "d1.vape.gg", "vape.gg", "www.vape.gg" }
		},
		new ClientDef
		{
			Name = "Pika Client",
			Color = (ConsoleColor)12,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[1] { "pikainjection.xyz" }
		},
		new ClientDef
		{
			Name = "198Macros Client",
			Color = (ConsoleColor)14,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[2] { "api.198macros.com", "198macros.com" }
		},
		new ClientDef
		{
			Name = "Prestige Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Both,
			JavawStrings = new string[6] { "dev.zprestige", "dev/zprestige", "zprestige", "Prestige-refmap.jsonPK", "prestige.mixins.jsonPK", "dev/zprestige/prestige/api/mixin/K.class" },
			DnsStrings = new string[2] { "api.prestigeclient.vip", "prestigeclient.vip" }
		},
		new ClientDef
		{
			Name = "Onyx Client",
			Color = (ConsoleColor)8,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[2] { "net/onyx/", "net.onyx." },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Orchard Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[4] { "client-orchard.refmap.jsonPK", "dev/orchard/orchard/aaaaaea.classPK", "dev/orchard/orchard/api/aaaaacc.classPK", "dev/orchard/orchard/api/aaaaado.classPK" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Krypton Client",
			Color = (ConsoleColor)10,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[3] { "dev/krypton/", "dev.krypton.", "skid/krypton" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Argon Client",
			Color = (ConsoleColor)13,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[6] { "dev/lvstrng/argon/", "lvstrng/argon", "dev/lvstrng/argon/PK", "dev/lvstrng/argon/Argon.classPK", "dev/lvstrng/argon/Main.classPK", "dev/lvstrng/argon/event/PK" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Boze Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[5] { "dev/boze/loader/KnotEntryPoint.class", "dev/boze/loader/KnotEntryPoint.classPK", "dev/boze/loader/KnotEntryPoint", "libboze.so", "libboze.dylib" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Dqrkis Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Undetectable Trident Fly. Requires Rain, RipTide" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "06dWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.elementars.eclient.command.commands.AntiVoidCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "3arthh4ck Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.earthhack.impl.commands.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "5C Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fifthcolumn.n.modules.AntiAim" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "22qq Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[3] { "com/ishland/vmp/ui/settings/SliderSetting", "dev/kir/cubeswithoutborders/client/mixin/EndCrystalItemMixin.class", "dev/kir/cubeswithoutborders/client/mixin/ClientPlayerEntityMixin.class" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Abstract",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.wms.abstractclient.mixin.mixins.MixinRenderEnderCrystal" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Achilles Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.src.main.template.rip.api.event.events.EntityHealthEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Agalar Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.mrhakan.agalarhack.Main" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "AimWhere Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "1.8.9-Forge.src.main.me.kiras.aimwhere.modules.combat.TPAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Alien Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.luminous.api.events.impl.EntityVelocityUpdateEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "AllahWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "allah.owns.me.allahware.guiscreen.hud.ArmorDurabilityWarner" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ananta Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ritomg.ananta.module.modules.combat.AutoXp" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Andy Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "DTool.command.impl.ArmorStand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ape Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.obamabob.apeclient.clickgui.windows.AuraSettings" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Apollo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.apollo.api.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ares Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "ares-fabric-1.16.src.main.dev.tigr.ares.fabric.event.player.AntiHitboxEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Arsenic Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "arsenic.injection.accessor.IMixinS12PacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Arsenic2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "blebdapleb.arsenic.arsenic.event.events.EventReach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Artemis Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "artemis.mods.Combat.Antibot" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Astera,Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.lyrica.commands.impl.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Asteria.rip Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "1.19.4.src.main.net.caffeinemc.phosphor.api.util.CrystalUtils" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Astralis Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "java.astralis.mixin.accessor.network.EntityVelocityUpdateS2CPacketAccessor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Astro.dev Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "international.astro.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Atlas Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "best.reich.ingros.commands.MacrosCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Atomic Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zeroX150.atomic.feature.command.impl.ForEach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Atrium Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me._3000IQPlay.atrium.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BBCWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bbcdevelopment.addon.bbcaddon.modules.combat.AntiBed" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Backdoored Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.backdoored.hacks.client.LogoutSpots" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Bape Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "mc.bape.module.blatant.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BeefSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.gamesense.api.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BerryBobus Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.phobos.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BetaX Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.niuren.events.event.TotemEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BigG Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.bigg.module.assist.NetWorkAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BigRat Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bleach.hack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BlackAndWhite Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ghosttypes.reaper.modules.chat.ArmorAlert" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BladeCore Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.bladecore.mixin.accessor.network.AccessorSPacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BleachHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.bleachhack.event.events.EventReach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Blessed Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "main.zov.blessed.crack.by.laqwrt.imagesBytes.CombatGuiImageBytes" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BloomWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.offeex.bloomware.mixin.particle.MixinTotemParticle" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BossWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bossware.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "BoyKisser Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.lambda.mixin.accessor.network.AccessorSPacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Bubby Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bubby.client.irc.pircBot.NickAlreadyInUseException" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Byte Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.syuto.bytes.module.impl.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Byte Utility Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.me.danny125.byteutilitymod.modules.combat.AntiBots" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "C.U.M Fusion Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.cum.fusion.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CX Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "minecraft.de.chrissx.mods.building.FastBreak" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Caizm Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cn.trollaura.mixin.IMinecraft" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cake Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "minecraft.CakeClient.modules.combat.AutoWtap" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Calypso Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.gavin.calypso.events.ArmorVisibilityEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Candy Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fc.client.candy.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CarrotHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.hero.onepop.mixins.OnePopMixinLayerArmorBase" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Catmi Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.catmi.command.commands.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Catmi Rewrite Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.catmi.command.commands.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CatsWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cats.gg.CatsWare.modules.Move.NoSlow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ChucKHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.chuck.chuckhack.events.block.GetBlockReachDistanceEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Claudius Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.crimp.claudius.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Click Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.noat.click.Clicker" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ClickCrystals Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.github.itzispyder.clickcrystals.ClickCrystals" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Coffee Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "coffee.client.feature.command.impl.ForEach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cookie Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.bebeli555.cookieclient.events.block.GetBlockReachDistanceEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cosmos Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cope.cosmos.asm.mixins.accessor.ISPacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CousinWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.ace.nordclient.command.commands.Spotify" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cr33pyWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.fxcte.creepyware.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cranberry Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "nl.snoworange.cranberry.features.module.modules.combat.AutoAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CrossSince Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.features.module.modules.combat.HitBox" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Crystal Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "minegame159.minegame159.meteorclient.events.entity.player.JumpVelocityMultiplierEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cue Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cn.origin.cube.event.events.player.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CurryMod Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.logging4j.currymod.mixin.ArmorFeatureRendererMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cursa Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.spartanb312.cursa.hud.huds.CombatInfo" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Curse Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.curseclient.client.extension.webhook.Webhook" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Cute Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "sb.love.hud.components.ArmorWarningComponent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "CwHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.cwhack.CrystalDataTracker" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Doomsday Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[3] { "8rK;Zq&e\\ >i?eY", "9+]0dtEHe1", "2ElA5U#T'e'" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Dent Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.dent.client.module.modules.combat.Revenge" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "DestroySquad Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.cmd.impl.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Devu Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.devu.features.module.modules.combat.Criticals" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Doki Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "just.monika.IQ???????????????.DokiDokiLegitClient" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "DotGod.cc Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.pignol.swift.api.mixins.MixinLayerArmorBase" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "DrugHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "ru.drughack.api.event.impl.EventFireworkVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Echo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[2] { "hack/echo/gg", "hack/echo/fG" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Elementars.com Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fail.mercury.client.client.modules.combat.AntiChainPop" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Elysian Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.elysian.client.module.modules.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Epsilon Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Client.src.main.club.eridani.epsilon.client.mixin.mixins.accessor.entity.AccessorEntityTippedArrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Epsilon+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "studio.coni.epsilon.mixin.mixins.accessor.entity.AccessorEntityTippedArrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Europa Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.europa.api.manager.event.impl.world.EventCrystalAttack" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Evangelion Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.evangelion.client.elements.ElementArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "EvliEye Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "gg.evlieye.commands.PotionCmd" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Evo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cf.warriorcrystal.evo.BitcoinMiner" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ExosWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "ru.levin.events.impl.move.EventNoSlow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FDP Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.forge.mixins.block.MixinBlockAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FabricHax Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.github.pranavgade20.fabrichax.automationhax.Scaffold" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FamilyFunPack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "family_fun_pack.commands.BlockAtCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FencingF+2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.fenci.fencingfplus2.events.player.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ferox Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.olliem5.ferox.api.util.module.CrystalPosition" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Fira Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.cout970.fira.coremod.mixin.MixinRenderEnderCrystal" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Fire Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "build.sources.main.dev.zprestige.fire.event.impl.RenderCrystalEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FireWork Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Firework-Client.src.main.com.firework.client.Features.CommandsSystem.Commands.WebhookCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FiveGuys Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.dev.fiveguys.module.combat.FastBow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Flawless Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.flawless.api.events.impl.TotemEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Floppa Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.brownzombie.floppa.event.events.EventRenderArmorLayer" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Fog Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.fogclient.entity.EntityPvPBot" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Forever Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "we.devs.forever.api.event.events.player.ReachEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ForgeHax Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.fiki.forgehax.api.spam.SpamTrigger" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Francium Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.gopro336.zenith.event.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Freemanatee Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zopac.freemanatee.event.KamiEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FrogWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fail.mercury.client.client.modules.combat.AntiChainPop" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FrostBurn Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.evaan.frostburn.module.modules.combat.AutoAnchor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "FutureX Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Method.Client.module.Onscreen.Display.Armor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Galactie Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.maxmods.learnfabric.features.module.impl.Categories.Combat" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GameSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.gamesense.api.event.events.ReachDistanceEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Gardenia Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.kambing.gardenia.Agent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Garuff Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.garume.Garuff.event.events.event.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Gate Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.thef1xer.gateclient.modules.combat.AutoTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GateClient 1.19.2",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.thef1xer.gateclient.modules.combat.TpReach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GeraldHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.gerald.hack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GhostBleach Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.lambdaurora.lambdynlights.event.events.EventReach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GishCode Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "i.gishreloaded.gishcode.hack.hacks.AimBot" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Gladiator Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "club.megyn.megyndotclub.modules.AnvilAuraModule" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Glass Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.forge.mixins.block.MixinBlockAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Glow Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.client.glowclient.mods.AntiPotion" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GrassWare.win Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zane.grassware.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "GumTune Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "rosegold.gumtuneclient.config.pages.GemstoneMacroAOTVRoutes" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Hanabi Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "life.hanabi.event.events.impl.player.EventNoSlow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "HayBale Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.luxtix.haybale.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "HemHacks Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.grilledham.hamhacks.mixin.MixinEntityVelocityUpdateS2CPacket" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Hiassi.su Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.hollow.sputnik.api.mixin.mixins.render.MixinLayerBipedArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "HitlerHax Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "mod.hitlerhax.event.events.HtlrEventTotemPop" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "HockeyWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.hockey.hockeyware.client.events.player.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Huzuni Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.halalaboos.huzuni.gui.widgets.ArmorStatusWidget" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Huzuni+2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cf.warriorcrystal.other.Colours" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "HydraWare+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "club.auth.hydraware.module.modules.combat.Anchor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Hydrogen Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.thealtening.auth.AltService" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Hypnotic Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.hypnotic.mixin.ChunkAccessor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ikea Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.vined.ikea.utils.DiscordWebhook" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Incoming Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "build.sources.main.me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Infinity2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.github.frontear.infinity.mixins.tweaks.autoclicker.MinecraftMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "InfinityLoop Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.jhlabs.image.KaleidoscopeFilter" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "InvincibilityHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.invincibilityhack.mixin.HealthUpdateS2CPacketMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Jackey Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "sources.codes.som.anthony.koffee.BlockAssembly" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Jex Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.dustin.jex.event.misc.EventEntityHitbox" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "JigokuSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "botnet.auth.jigokusense.module.modules.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Jobless Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.dov.jobless.client.managers.spotify.Song" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "JorgitoHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ijese.jorgitohack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Juice Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "clientname.extras.WebhookSender" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "KAMI Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zeroeightsix.kami.feature.module.Module" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kami++ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "ssl.wastaken.kamipp.DiscordPresence" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kami5 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "tech.mmmax.kami.api.binds.IBindable" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kamiblue Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.kamiblue.client.mixin.MixinLoaderForge" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kana Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cypphi.kana.EventHandler" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kappa Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.slmpc.kappaclient.asm.mixin.ClientConnectionMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "KettleHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cn.origin.cube.module.modules.combat.KillAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kevin Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "minecraft.kevin.module.modules.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kiwi Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.tangykiwi.kiwiclient.gui.hudeditor.components.ArmorComponent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Koks Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.thealtening.api.TheAltening" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Konas Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "build.sources.main.me.darki.konas.command.commands.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Korppu Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.dev.mlml.korppu.module.modules.AntiAim" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kura Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.windyteam.kura.command.commands.web.YoutubeDownload" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Kura NextGen Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.dyzjct.kura.mixin.block.MixinBlockWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LBounce Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.features.module.modules.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lambda Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.lambda.mixin.render.ArmorFeatureRendererMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lantern Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.features.module.modules.player.AntiVoid" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LavaHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "server.src.main.the.kis.devs.server.websockets.AbstractWebSocket" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Leave Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.leave.old.Utils.NoSlowDownUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Legacy Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.dev.legacy.api.event.events.misc.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LeuxBackdoor Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.accessmodifier364.leuxbackdoor.client.event.events.EventRenderArmorOverlay" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiquidBounce Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.mixins.lithium.MixinChunkAwareBlockCollisionSweeperBlockPos" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiquidBounce+ Reborn Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.forge.mixins.block.MixinBlockAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiquidCat Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.forge.mixins.block.MixinBlockAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiquidShadow Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.features.module.modules.combat.AntiFireBall" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiquidX Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.features.module.modules.combat.NoClickDelay" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ListedHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.listed.listedhack.client.event.events.EventGetBlockReachDistance" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LiveSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "livesense.livesense.module.modules.CrystalTriggerBot" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LmaoBox Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "lmaobox.holyfuckthisismodulesfolder.categories.category.AntiBedAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lover Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.blackhig.zhebushigudu.lover.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lucky Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "just.monika.LiteraruteMC.Lucky.config.ConfigManager" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "LumaHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.api.util.BurrowUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lumina Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.stormcph.lumina.module.impl.category_mng.impl.CombatCata" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Lynx Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.based.lynx.module.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MCP Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.dev.wrrulosdev.mcpclient.client.commands.cmd.AuthMeVelocityExploitCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MacHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "mac.hack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MackMod Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.hause.mackmod.module.modules.combat.Criticals" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Marlow Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.mommymarlow.marlowclient.module.impl.combat.AutoAnchor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "McDonald Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.perry.mcdonalds.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MedusaWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "medusa.ware.module.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Medved Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.me.ghluka.medved.mixin.ExampleMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MelodySky Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "java.xyz.Melody.ClientLib.SkyblockArea" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Melon Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.zenhao.melon.mixin.block.MixinBlockWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MelonHack+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "jibet.zenhao.melon.mixin.client.MixinBlockWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Mercury Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fail.mercury.client.client.modules.combat.AntiChainPop" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Meteor Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "meteordevelopment.meteorclient.commands.arguments.MacroArgumentType" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Meteor+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "nekiplay.meteorplus.features.modules.combat.AntiBotPlus" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "MetteroV2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "meteordevelopment.meteorclient.events.entity.player.CobwebEntityCollisionEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Mint Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "mint.events.CrystalAttackEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Mint2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.melbourne.commands.impl.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Mirai Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.Mirai.impl.module.combat.AutoLog" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Misericordia Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "halq.misericordia.fun.executor.modules.combat.AutoWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Moloch.su Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.afterdarkness.moloch.event.events.render.RenderBossHealthEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Momentum Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.linus.momentum.gui.hud.element.AnchorPoint" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Monke Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "monke.modules.combat.Aimbot" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Moonlight (Meadows) Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.kawaiizenbo.moonlight.Config" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Moonlight3 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.moonlight.event.events.CrystalAttackEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Mousse Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.snoworange.mousse.event.listeners.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Myau Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "myau.mixin.MixinBlockWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NClient Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.ngames.nclient.hack.hacks.AdvClickerDelays" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Nami Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "nami-api.src.main.namidevelopment.kiriyaga.api.core.TotemCounterService" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NanoSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.supermic.nanosense.mixins.accessor.entity.AccessorEntityTippedArrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Neko+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.vaimok.nekoplus.api.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Neptunium Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.corruptionhades.vapemenu.module.impl.combat.Criticals" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Nicotine Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.nicotine.events.RenderArmorEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NightX Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.aspw.client.features.module.impl.movement.speeds.velocity.Velocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NineHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ninethousand.ninehack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Noat Wurst+2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.travis.wurstplus.wurstplustwo.guiscreen.hud.WurstplusArmorDurabilityWarner" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NobleSix Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.noblesix.hl32k.HL32K" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NoobHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.awsomemanpop1.noobhack.module.modules.combat.KillAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Norules Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Norules.com.viaversion.viabackwards.VelocityPlugin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Notorious Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.gavin.notorious.hack.hacks.chat.PotionAlert" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NullPoint Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.nullpoint.api.events.impl.TotemEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "NutGod.CC Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zeroeightsix.kami.KamiMod" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Oak Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.leeeaf.oakclient.event.events.TotemUsedEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "OmegaHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "OmegaHack Rewrite Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "keystrokesmod.client.module.modules.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "OnePop Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "rina.onepop.club.api.util.world.CrystalUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Onigiri Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.kankantari.onigiriclient.OnigiriClient" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Orion Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ghosttypes.orion.modules.chat.ArmorAlert" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Osiris Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.finz0.osiris.command.commands.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Outrage Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "pw.yallxe.outrage.modules.modules.combat.AutoTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "OyVey Rewrite Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "OyVey+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.muffin.oyveyplus.api.utils.CrystalUtils" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ozark Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.trambled.ozark.mixins.MixinBossHealth" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PGz Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.phobos.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Past Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.olliem5.past.api.util.world.CrystalUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PastiqueV2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.rubberduck.pastique.mixin.ClickableWidgetMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PepsiMod Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.daporkchop.pepsimod.gui.clickgui.window.WindowCombat" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PerryPhobos Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.phobos.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PhoboxNotGay Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.phobos.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PigHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.earth.phobos.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Piston Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.pistonmaster.pistonclient.gui.modules.combat.AutoTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Pocket Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "gateway.EaglercraftXBungee.src.main.net.lax1dude.eaglercraft.v1_8.plugin.gateway_bungeecord.server.HttpWebSocketHandler" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PollosHook Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.pollos.polloshook.api.command.args.MacroArgument" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Postman++ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.srgantmoomoo.mixin.mixins.MixinBlockWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "PubDLC Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "xyz.pub.api.events.impl.EventPopTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Qubit Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "org.quantumclient.qubit.mixin.MixinEntityVelocityUpdateS2CPacket" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Raion Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.robeart.raion.client.events.events.entity.AddEntityVelocityEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Raven B++ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "keystrokesmod.client.module.modules.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "RavenWeave Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.pianopenguin471.mixins.IS12PacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Razmorozka Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.amfero.razmorozka.Discord" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Realth Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.hollow.sputnik.api.mixin.mixins.render.MixinLayerBipedArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Reaper Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.ghosttypes.reaper.modules.chat.ArmorAlert" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Rebirth Alpha Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "build.tmp.expandedArchives.forge-1.12.2-14.23.5.2860-inject_src.jar_9dc3fbaa5ca7b66255ea5693cd3b5294.net.minecraft.advancements.critereon.package-info" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Rebirth Nextgen Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.rebirthclient.api.events.impl.TotemEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Reflection Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "xside.reflection.modules.movement.AntiWeb" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "RenoSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.sjnez.renosense.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "RenoSenseTwo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Rat.RAT.com.sun.jna.platform.mac.DiskArbitration" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "RerHack.club Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "club.shrimphack.swag.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Resilience Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.krispdev.resilience.command.commands.CmdKillAuraMode" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Reznya Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "zimnycat.reznya.utils.KillAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Rocan Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.rina.rocan.api.util.crystal.BlockUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "RoseGold Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "rosegoldclient.commands.ChangeVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ruby Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.zprestige.ruby.manager.TotemPopManager" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Ruhama Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bleach.a32k.MapPeek" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SHGR Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.kamiskidder.shgr.SHGR" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SMPHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.fabricmc.smphack.Hacks.AimBot.AutoAim" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SafePoint+2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "safepoint.two.core.event.events.CrystalAttackEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SafePoint.club Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "thefellas.safepoint.impl.modules.combat.AC_KillAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Satellite Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.github.satellite.features.module.combat.AntiCrystal" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Selene Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "mod.selene.api.utils.TotemPopChams" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Seppuku Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.rigamortis.seppuku.api.event.gui.EventRenderPotions" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SerenityCE Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "host.serenity.serenity.modules.combat.AntiKnockback" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SexHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.noat.sexhack.client.guiscreen.hud.WurstplusArmorDurabilityWarner" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ShafferHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "ShafferHackSRC.build.sources.main.me.HHA.shafferhack.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ShellSock Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.netease.mc.modSS.mod.mods.COMBAT.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Shoreline NEW Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.shoreline.client.api.config.MacroConfig" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ShrimpHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "aids.dev.shrimphack.auth.WebhookInformer" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Silence Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Silk Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cc.silk.module.modules.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SkidBounce Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.ccbluex.liquidbounce.injection.forge.mixins.block.MixinBlockAnvil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Skidd.ed Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "main.skiddedclient.mixins.ChunkAccessor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Skilled Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.vene.skilled.modules.mods.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Slack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cc.slack.features.modules.impl.combat.AntiFireball" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Smok Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "! Smok.src.main.me.sleepyfish.smok.rats.impl.blatant.Aura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sn0w Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.skitttyy.kami.api.binds.IBindable" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sol Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.github.solclient.client.event.impl.HitboxRenderEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sorus Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Core.src.main.org.sorus.client.module.impl.chatmacros.ChatMacros" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "SpiderSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.gamesense.api.event.events.ReachDistanceEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Splash Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "splash-server-master.src.main.server.website.Website" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Stay Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.stay.features.modules.combat.Anti32KTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sudo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "sudo.core.hwid.utils.Webhook" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sumo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.fishermen.fpsdisplay.settings.Killaura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sunshine Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "nl.chromaticvision.sunshine.impl.module.modules.misc.SilentPearl" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sushi Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.sushiclient.client.command.parser.BlockArrayParser" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Swift Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.pignol.swift.api.mixins.MixinLayerArmorBase" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Sydney Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.aidan.sydney.commands.impl.MacroCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Syracuse Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.fabricmc.fabric.event.impl.EndCrystalExplosionMcPlayerEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "System Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dlindustries.vigillant.system.mixin.EndCrystalItemMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "THSense Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.Skid.Jello.Opacity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Tarasande Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "package-mod-fixes.src.main.su.mandora.tarasande_mod_fixes.injection.mixin.baritone.MixinLookBehavior" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "TeddyWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.chompchompdead.teddyware.client.module.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Temple Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "xyz.templecheats.templeclient.event.events.render.ArmorEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Tensor Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.tensor.backend.mixins.ArmorFeatureRendererMixin" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ThunderHack Recode Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "thunder.hack.core.manager.client.MacroManager" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Tokyo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.github.racoondog.tokyo.commands.LookAtCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Tomato Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "events.EventVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Toxic.club Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.endr.toxic.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "TransWare Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "fr.undev.transware.module.combat.Aura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Trinity Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.leon.trinity.events.main.EventGetBlockReachDistance" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Trinity+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.leon.trinityplus.events.main.EventGetBlockReachDistance" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "TrollGod.cc Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.hollow.trollgod.api.mixin.mixins.render.MixinLayerBipedArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Trollhack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.luna5ama.trollhack.mixins.accessor.entity.AccessorEntityTippedArrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "TurcoHack.cc Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "zirve.loves.mans.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Turok Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.oldturok.turok.module.modules.combat.AntiKnockback" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "UZI Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.kix.uzi.api.game.impl.packet.AccessorSPacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "UZI Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "io.fishermen.fpsdisplay.settings.AutoGapple" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Uop.cc Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Urmomia Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.urmomia.events.entity.player.JumpVelocityMultiplierEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Vapid Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.pyr0byte.vapid.modules.ModuleAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Vertex Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "vertex.client.feature.command.impl.ForEach" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "VeteranHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.veteran.hack.command.commands.GenerateWebsiteCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Virgin Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "bre2el.fpsreducer.feature.module.modules.combat.AimAssist" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Vox Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.rabies.vox.modules.modules.AutoClickerModule" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Vrpos Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "vp.client.vrpos.module.combat.CrystalAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "VydraHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.vydra.death.screen.modules.impl.combat.SkullBurrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "W1seHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "build.sources.main.me.wise.w1sehack.api.event.CrystalBlockRenderEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Walksy Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "net.walksy.client.events.client.GetVelocityMultiplierEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "WhiskerZ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.lambda.mixin.accessor.network.AccessorSPacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Winter Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cc.winterclient.client.event.ext.scenarios.EventArrowLoose" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Wiz Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "WizClient.modules.movement.NoSlowdown" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Wurst+1 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.travis.wurstplus.module.modules.combat.Aura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Wurst+2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.travis.wurstplus.wurstplustwo.guiscreen.hud.WurstplusArmorDurabilityWarner" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Wurst+3 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.travis.wurstplusthree.command.commands.BurrowBlockCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Wurst- Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Public Modules W-.OldAutoTotem" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Xdolf Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "minecraft.com.darkcart.xdolf.clickgui.windows.WindowAura" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Xenophyre Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.krymz0n.xenophyre.impl.module.combat.AutoArmor" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Xulu Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "xuluv1.5.2.com.elementars.eclient.command.commands.AntiVoidCommand" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Xulu+ Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.NewTotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ZSpaceHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "dev.zspacehack.gui.ArmorHUD" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zeon Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "crystal.addons.CrystalCL" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ZeroHack Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cum.xiaomao.zerohack.mixins.accessor.entity.AccessorEntityTippedArrow" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "ZeroTwo Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.сс.zerotwo.api.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zinc Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "com.zinc.hack.api.utils.CombatUtil" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zispanos Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.zeroeightsix.kami.feature.module.Module" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zodiac Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "cat.yoink.zodiac.module.modules.combat.AutoCrystal" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zori Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.alpha432.oyvey.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zyklon Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "client.src.respectful.rapist.client.mapping.mappings.S12PacketEntityVelocity" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zenith Macros Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[1] { "zenith-license.fly.dev" }
		},
		new ClientDef
		{
			Name = "reDACTED Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "me.tastybulb.asylum.api.event.events.TotemPopEvent" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Xenon V2 Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "/com/xenon/XenonClient.class" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Karma Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[2] { "karma.rip", "Karma.rip" }
		},
		new ClientDef
		{
			Name = "Velaris Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[1] { "velaris-auth.tvanvinkenroye.workers.dev" }
		},
		new ClientDef
		{
			Name = "anamvmnt Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.DnsCache,
			JavawStrings = System.Array.Empty<string>(),
			DnsStrings = new string[1] { "anamvmnt" }
		},
		new ClientDef
		{
			Name = "Water Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[2] { "com/water/mixin/AbstractClientPlayerEntityMixin.classPK", "/com/water/WaterClient.class" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Noxx Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[2] { "LICENSE_noxx-clientPK", "assets/noxx-client/PK" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Calcium Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[1] { "Calcium Client utility mod" },
			DnsStrings = System.Array.Empty<string>()
		},
		new ClientDef
		{
			Name = "Zelith Client",
			Color = (ConsoleColor)11,
			StringColor = (ConsoleColor)15,
			Mode = ScanMode.Javaw,
			JavawStrings = new string[2] { "zelith-refmap.jsonPK", "com/zelith/mixin/" },
			DnsStrings = System.Array.Empty<string>()
		}
	};

	private static readonly string[] GenericFlags = new string[621]
	{
		"USN Journal Cleaner", "Delete USN Journal", "Self Destruct", "Generic Selfdestruct", "Saves the last modified date after self destruct", "Anti SS Tool", "String Cleaner", "Possible Destruct", "CwCrystal", "CwCrystalOld",
		"CwCrystal2", "MarlowCrystalReWrite", "AnchorMacroRewrite", "AnchorMacro", "AnchorMacroRe", "AntiAntiCw", "AutoDtap", "AutoDtaps", "Auto Crystal", "Crystal Optimizer",
		"Generic Crystal Optimizer", "Crystal Clicker", "Double Crystal", "Double Anchor", "Anchor Exploder", "Anchor Placer", "MarlowAnchor", "Generic autoanchor", "AutoAnchor", "autoanchor",
		"CwCrystalOld", "HotbarRestock", "Auto Totem", "AutoTotem", "Auto Inv Totem", "AutoInventoryTotem", "Totem Offhand", "InventoryTotemLegit", "Hover Totem", "Auto Hit Crystal",
		"AutoHitCrystal", "Auto Double Hand", "AutoDoubleHand", "AutoDHandReWrite", "Auto Retotem", "Autoretotem", "legit retotem", "Force Totem", "Auto Switch To Totem", "Auto Totem Buy",
		"TriggerBot", "Stray Bypass", "Kill Aura", "CrystalAura", "MaceAura", "Silent Mace", "Mace Aim", "Mace Swap", "Mace Hit", "Aim Assist",
		"Silent Aim", "BowAimbot", "ClickAimassist", "Auto WTap", "AutoWTap", "W Tap", "Shield Disabler", "Auto Shield Breaker", "Generic Shieldbreaker", "No Miss Delay",
		"Auto Hit Crystal", "Static HitBoxes", "Static Hitboxes", "Totem Hit", "Auto Dtap", "AutoDtap", "NoShieldDelay", "Disable Shields", "Generic disable shield", "AntiInvis",
		"Attack invisibles", "Only Crit", "Only Crit Sword", "Only Crit Axe", "Fake Punch", "Damage Tick", "Anti-Weakness", "Ghost Obby", "Fake Ghost", "No Jump Delay",
		"Auto Jump Reset", "NoJumpDelay", "Fast Place", "No Break Delay", "FastBreak", "Fake Lag", "Ping Spoof", "Pack Spoof", "Static HitBoxes", "WebMacro",
		"Elytra Swap", "Elytra Glide", "Elytra Predict", "Auto Firework", "Firework Macro", "Fast Bridge", "BridgeAssist", "Fast Swim", "Auto Sprint", "Auto sneak",
		"No Bounce", "Anti Trap", "InventoryMove", "AutoLootYeeter", "Auto Looter", "AutoLoot", "Chest Stealer", "Auto Pickaxe", "Auto Tool", "Auto Mine",
		"Auto Eat", "Auto Pot", "Auto Pot Refill", "Potion Refill", "Auto XP", "Fast EXP", "Auto Sell", "Shulker Dropper", "Bone Dropper", "Key Pearl",
		"Cord Snapper", "Auto Tpa", "Auto MineCart", "Auto Crafter", "Auto Web", "Auto Spawner Sell", "Auto Restock", "AutoPearlRestock", "HotbarRestock", "Player ESP",
		"Storage ESP", "Block Esp", "Entity ESP", "Kelp ESP", "Trident ESP", "Arrow ESP", "Circle ESP", "Item ESP", "Netherite Finder", "Health Indicators",
		"Target HUD", "Rtp Base Finder", "RTP End Base Finder", "Tunnel Base Finder", "Auto Clicker", "Autoclicker", "Click Simulation", "Crystal Clicker", "Auto Hit Crystal", "Walksy Optimizer",
		"Crystal Optimizer", "blatant mode", "Donut SMP Bypass", "Fakeplayer", "Fake Lag", "AutoHeadBob", "Auto HeadBob", "AutoAgro", "AutoLootYeeter", "Kill Aura",
		"Auto Armor", "Autoarmor", "Bed Macro", "Quick Macro", "Trap Save", "Anti Bot", "Pack Spoof", "Ping Spoof", "AutoLootYeeter", "Auto Loot",
		"Cord Snapper", "Key Pearl", "Elytra Swap", "Mace Swap", "Auto Tool", "Auto Mine", "Bone Dropper", "Auto Sell", "Shulker Dropper", "Anti Trap",
		"Replace Mod", "Bypasses stray's Anti-TriggerBot", "Stops while Auto Crystal is running", "Helps you do the air place/double anchor", "Checks if the player is blocking your hits with a shield", "Target hud will disappear after 10 seconds", "Key to add/remove friends", "Key that starts double anchoring", "Key to activate the chest stealer", "Key to enabled the module",
		"Settings for the client", "For servers with freeze plugins that don't let you open the GUI", "Enables LGBTQ mode", "Doesn't let you hit friends", "Disables aim assist for friends", "Tells you if you're aiming at a friend or not", "Automatically aims at players for you", "Aims at the last attacked player", "Stop at Target Vert", "Stop at Target Horiz",
		"Precision of the target position", "Automatically blows up respawn anchors for you", "Switch Chance", "Glowstone Delay", "Glowstone Chance", "Explode Chance", "Only Charge", "Automatically crystals fast for you", "Times your crystals for a perfect d-tap", "Predict Damage",
		"Predict Crystals", "Automatically hit-crystals for you", "Automatically opens and closes the inventory for you", "Automatically throws health potions when low on health", "Refills your hotbar with potions", "Makes your crystals disappear faster client-side so you can place crystals faster", "Equips a totem in your totem and offhand slots if a totem is hovered", "Switches to your totem slot and offhands a totem if you dont have one already", "Automatically hits players for you", "Will hit the player no matter if you're eating or blocking with a shield",
		"Automatically clicks for you", "Automatically throws XP bottles for you", "Lets you move freely around the world without actually moving", "Holds back packets making the server think your internet connection is bad.", "Prevents you from certain actions", "Renders players through walls", "Renders storage blocks through walls", "Donut Bypass", "Auto-aims at nearest player below you when flying with elytra and holding a mace.", "Only aim when using elytra",
		"Only When Flying", "Only With Mace", "Only aim when holding a mace", "Mace Hit", "Switches to a mace when attacking.", "Walksy Optimizer but more customizable", "Simulates actual mouse clicks when placing crystals", "Requires two keys to be pressed simultaneously to open GUI", "Anti Aliasing | This can impact performance if you're using tracers but gives them a smoother look |", "Expands a player's hitbox.",
		"Module that helps you escape Polish traps", "Automatically drops bones from spawner", "Drop delay", "Goes to shop buys shulkers and drops automatically", "It detects whenever the hungerbar/health falls a certain threshold, selects food in your hotbar, and starts eating.", "Switches to a firework and uses it when you press a bind.", "Module that allows players to automatically mine", "Module that automatically switches to best tool", "Automatically starts flying when right-clicking firework rocket while standing still", "Spams use action.",
		"Move freely with smooth camera", "Switches to an ender pearl and throws it when you press a bind", "Boosts you when using riptide with a trident.", "Out of water", "Highlights selected blocks through walls", "Highlights kelp that reaches the water surface for base finding", "Draws a line from your player to the other", "Draws a line from your player to the storage block", "Highlights drowned with tridents", "This module makes it so you can't do certain stuff if you have a player friended!",
		"legit retotem", "Puts a totem in your hotbar as well, if enabled (Setting below will work if this is enabled)", "When you get close to a player your aim sticks to the player.", "Aim at head", "Automatically clicks.", "Left Click Delay", "Right Click Delay", "Performs critical attacks when you hit your target.", "Only KillAura", "Only performs crits when using killaura.",
		"Only attacks an entity when a specified weapon is in your hand.", "Prevents you from being moved by external forces.", "Allows movement while inventory is open", "Allows you to hit the player from a distance", "BridgeAssist", "Automatically shifts on edge of block when you hold block in hand.", "Fly faster while using Elytra.", "Swim faster in water", "Allows you to fly", "Automatically places web.",
		"Seamlessly swap between an Elytra and a Chestplate with a configurable keybinding", "If elytra is not in hotbar it will move it from inventory to preferred slot", "Stops crystalling when a player dies nearby", "Automatically equips a totem in your offhand and main hand if empty", "Automatically Places 2 anchors", "Equips a totem in offhand and optionally hotbar when hovering over one in inventory", "BlockESP", "ChatSpammer", "autoweapon", "BowAssist",
		"Throw Pot", "Pot Delay", "Silent Swap", "Automatically crafts items when crafting table is open", "Trap Save", "Target Mobs", "Target Players", "Reveals players who are invisible.", "The health at which the totem will be placed into your hand.", "Makes all attacks into critical strikes.",
		"Allows you to reach further.", "Radius that TriggerBot will trigger.", "Determines when AutoEat will trigger.", "Automatically switch to fishing rod before casting.", "Allows the player to walk on water.", "Prevents fall damage.", "Makes it so the user can jump very quickly.", "Automatically plants, fertilizes, and harvests crops.", "Syracruse Client", "Macro anchor",
		"Cw Crystal", "Fake cps", "Attack Delay", "Switch Delay", "Speed Multiplier", "Sword Delay", "Axe Delay", "Sticky Aim", "Slot selection", "Dysplays Hud",
		"Autodoublehand", "Legit Totem", "Switch Back", "Double Glowstone", "Height Expansion", "Width Expansion", "throw delay", "Vertical Speed", "Horizontal Speed", "Speed Delay",
		"Stop on Kill", "Equip Delay", "hit delay", "Auto Switch", "Attack Players", "Stop On Crystal", "Switches to totem if low on health", "Crystal Aura", "After you move your mouse aim assist will stop working for the selected amount of time", "Makes the CPS hud think you're legit",
		"Explode Delay", "No break Delay", "Force Totem", "Place Delay", "Auto Tpa", "Auto Spawner Sell", "player 3sp", "Storage 3SP", "Item ESP", "NoShieldDelay",
		"Elytra Predict", "Fast Swim", "WebMacro", "Silent Mace", "Crystal Clicker", "Firework Macro", "Place Chance", "Break Chance", "Particle Chance", "Attack Mobs",
		"Selected Slot", "Friend Key", "Player is friend", "Anti-Attack", "Anti-aim", "Stop at Target Vertical", "Stop at Target Horizontal", "Look at Nearest", "Wait on Move", "Aim At",
		"X Coords", "Y Coords", "Hud Timeout", "In Air", "Glowstone Misplace", "Anchor on Anchor", "E-chest click", "Default spam message", "Enable While Moving", "Only Blocks",
		"Aimassist", "Autototem", "Anti Resource Pack", "Crysta lAura", "fast place", "Auto crystal", "Auto shield breaker", "Auto loot", "Anchor macro", "Fast break",
		"Auto sprint", "Click Aimassist", "AutoCrystal", "Auto Crystal", "AutoHitCrystal", "AutoAnchor", "Auto Anchor", "DoubleAnchor", "Double Anchor", "SafeAnchor",
		"Safe Anchor", "Anchor Macro", "AutoTotem", "Auto Totem", "HoverTotem", "Hover Totem", "InventoryTotem", "Auto Inventory Totem", "Auto Totem Hit", "AutoPot",
		"Auto Pot", "Auto Pot Refill", "AutoArmor", "Auto Armor", "ShieldDisabler", "Shield Disabler", "AutoDoubleHand", "Auto Double Hand", "AutoClicker", "AutoMace",
		"Auto Mace", "MaceSwap", "Mace Swap", "Spear Swap", "Automatically axe and mace shielded players", "Stun Slam", "AimAssist", "Aim Assist", "TriggerBot", "Trigger Bot",
		"Silent Rotations", "FakeLag", "Fake Lag", "Fake Punch", "ElytraSwap", "Elytra Swap", "Walksy Optimizer", "KeyPearl", "Key Pearl", "Loot Yeeter",
		"Fast Place", "Place blocks faster", "Auto Breach", "Freecam", "Move freely through walls", "No Clip", "Freeze Player", "LWFH Crystal", "Activate Key", "Click Simulation",
		"On RMB", "No Count Glitch", "No Bounce", "NoBounce", "Removes the crystal bounce animation", "Place Delay", "Break Delay", "Fast Mode", "Place Chance", "Break Chance",
		"Stop On Kill", "Damage Tick", "Anti Weakness", "Particle Chance", "Trigger Key", "Switch Delay", "Totem Slot", "Smooth Rotations", "Rotation Speed", "Use Easing",
		"Easing Strength", "While Use", "Stop on Kill", "Glowstone Delay", "Glowstone Chance", "Explode Delay", "Explode Chance", "Explode Slot", "Only Charge", "Anchor Macro",
		"Reach Distance", "Min Height", "Min Fall Speed", "Attack Delay", "Breach Delay", "Require Elytra", "Auto Switch Back", "Check Line of Sight", "Only When Falling", "Require Crit",
		"Show Status Display", "Stop On Crystal", "Check Shield", "On Pop", "Predict Damage", "On Ground", "Check Players", "Predict Crystals", "Check Aim", "Check Items",
		"Activates Above", "Blatant", "Force Totem", "Stay Open For", "Auto Inventory Totem", "Only On Pop", "Vertical Speed", "Swap Speed", "Strict One-Tick", "Mace Priority",
		"Min Totems", "Min Pearls", "Totem First", "Drop Interval", "Random Pattern", "Loot Yeeter", "Horizontal Aim Speed", "Vertical Aim Speed", "Include Head", "Web Delay",
		"Holding Web", "Not When Affects Player", "Hit Delay", "Switch Back", "Require Hold Axe", "Fake Punch", "placeInterval", "breakInterval", "stopOnKill", "activateOnRightClick",
		"damagetick", "holdCrystal", "fakePunch", "Refills your hotbar with potions", "Keps you sprinting at all times", "Places anchor, charges it, protects you, and explodes", "Auto swap to spear on attack", "Anti Web", "AutoWeb", "Places Webs On Enemies",
		"Macro Key", "Auto Pot", "Auto Cart", "XP Macro", "Auto LavaingsMix", "Cart Trap", "Safe Cart", "LegitTridentFly", "AntiTrap", "AutoTreeFarmer",
		"AuctionSnipercla", "RTPBaseFinder", "Auto manages both hands for combat efficiency", "Standard placement macro", "REOFFHAND_TOTEM", "Attacks instantly when enemy pops a totem", "Advanced placement macro", "Expands entity hitboxes to make them easier to hit.", "Jumps when you take damage to reduce knockback.", "Breaks all spawners around you when players are nearby and dumps your inventory in an e-chest",
		"FakeScoreboard", "Undetectable Trident Fly. Requires Rain, RipTide", "Helps you escape traps by removing certain entities.", "Automatically sells items from your hotbar.", "AFK farms 2x2 spruce podzol patches with auto refill", "Automatically sells all items in your inventory.", "Snipes items on auction house for cheap", "Finds bases by digging down", "Automatically buys items from the common crate", "Automatically buys/sells shulkers and shulker shells with player targeting",
		"Automatically buys selected items from PVP shop category", "Target Bone", "Switch Target Key", "Prevents you from being kicked for being AFK by rotating your view", "AutoBoneOrder", "SilentHomeSetter", "Panic close the GUI instantly", "TunnelBaseFinder", "Amethyst ESP", "Mob ESP",
		"Sus ESP", "Hole ESP", "Anchor Macroa", "Triggerbot", "SpearSwap", "ChunkFinder", "Shield Breaker", "COMBAT/Shield Breaker/enabled", "Single anchor", "tuff chunk finder",
		"Pearl ESP", "automine", "sus chunk finder", "AutoCrystal", "Invtotem", "Piston ESP", "Swing Speed", "Manual tunnel", "breach swap", "swingspeed",
		"Base ESP", "Chunkfinder", "AH Sniper", "Trident ESP", "Bedrock hole ESP", "Light ESP", "Fake Pay", "Fake Payments", "Fake Roles", "Spawner Finder",
		"Stash Finder"
	};

	private static readonly HashSet<string> ExactMatchGenericFlags;

	[DllImport("kernel32.dll")]
	private static extern nint OpenProcess(uint P_0, bool P_1, int P_2);

	[DllImport("kernel32.dll")]
	private static extern bool ReadProcessMemory(nint P_0, nint P_1, byte[] P_2, int P_3, out int P_4);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint P_0);

	[DllImport("kernel32.dll")]
	private static extern int VirtualQueryEx(nint P_0, nint P_1, out MBI P_2, uint P_3);

	[DllImport("dnsapi.dll", CharSet = (CharSet)3, SetLastError = true)]
	private static extern int DnsGetCacheDataTable(out nint P_0);

	[DllImport("dnsapi.dll")]
	private static extern void DnsFree(nint P_0, int P_1);

	[DllImport("ntdll.dll")]
	private static extern int NtQuerySystemInformation(int P_0, nint P_1, int P_2, out int P_3);

	[DllImport("ntdll.dll")]
	private static extern int NtQueryObject(nint P_0, int P_1, nint P_2, int P_3, out int P_4);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DuplicateHandle(nint P_0, nint P_1, nint P_2, out nint P_3, uint P_4, bool P_5, uint P_6);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("kernel32.dll", CharSet = (CharSet)3, SetLastError = true)]
	private static extern uint QueryDosDevice(string P_0, StringBuilder P_1, int P_2);

	private static void Main(string[] P_0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
			Console.Title = "Meow Client Fucker By Tonynoh";
			Console.Clear();
			PrintBanner();
			if (!IsAdmin())
			{
				C.W((ConsoleColor)5, "WARNING: Not running as administrator!");
				C.W((ConsoleColor)5, "Memory scanning requires elevated permissions.");
				Console.WriteLine();
				C.W((ConsoleColor)5, "Continue anyway? (Y/N): ", false);
				ConsoleKeyInfo val = Console.ReadKey();
				Console.WriteLine();
				if ((int)((ConsoleKeyInfo)(ref val)).Key != 89)
				{
					return;
				}
				Console.WriteLine();
			}
			C.W((ConsoleColor)15, "=== MEOW CLIENT FUCKER ===");
			Console.WriteLine();
			C.W((ConsoleColor)5, "[1] Start Scan");
			C.W((ConsoleColor)5, "[2] Exit");
			Console.WriteLine();
			C.W((ConsoleColor)5, "Select option: ", false);
			ConsoleKeyInfo val2;
			do
			{
				val2 = Console.ReadKey(true);
				if (((ConsoleKeyInfo)(ref val2)).KeyChar == '1')
				{
					Console.WriteLine();
					RunFullScan();
					break;
				}
			}
			while (((ConsoleKeyInfo)(ref val2)).KeyChar != '2');
		}
		catch (System.Exception ex)
		{
			C.W((ConsoleColor)5, "\nCRITICAL ERROR: " + ex.Message);
			C.W((ConsoleColor)5, "\nStack Trace:\n" + ex.StackTrace);
		}
	}

	private static void RunFullScan()
	{
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Invalid comparison between Unknown and I4
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		Console.Clear();
		PrintBanner();
		List<Process> val = Enumerable.ToList<Process>(Enumerable.Concat<Process>((System.Collections.Generic.IEnumerable<Process>)Process.GetProcessesByName("javaw"), (System.Collections.Generic.IEnumerable<Process>)Process.GetProcessesByName("java")));
		int count = val.Count;
		string text = count switch
		{
			0 => "[INFO] Minecraft is not running.", 
			1 => "[INFO] Found 1 Java process.", 
			_ => $"[INFO] Found {count} Java processes.", 
		};
		int num = 27 - text.Length / 2;
		if (num < 0)
		{
			num = 0;
		}
		string text2 = new string(' ', num) + text;
		Console.WriteLine();
		Console.ForegroundColor = (ConsoleColor)15;
		Console.WriteLine(text2);
		Console.ResetColor();
		Console.WriteLine();
		bool flag = false;
		Dictionary<int, Dictionary<ClientDef, int>> val2 = new Dictionary<int, Dictionary<ClientDef, int>>();
		Dictionary<int, Dictionary<string, int>> val3 = new Dictionary<int, Dictionary<string, int>>();
		Dictionary<int, HashSet<string>> val4 = new Dictionary<int, HashSet<string>>();
		ClientDef[] array = Enumerable.ToArray<ClientDef>(Enumerable.Where<ClientDef>((System.Collections.Generic.IEnumerable<ClientDef>)Clients, (Func<ClientDef, bool>)((ClientDef c) => c.Mode == ScanMode.DnsCache || c.Mode == ScanMode.Both)));
		Dictionary<ClientDef, int> val5 = new Dictionary<ClientDef, int>();
		try
		{
			string text3 = ReadDnsCache().ToLowerInvariant();
			ClientDef[] array2 = array;
			foreach (ClientDef clientDef in array2)
			{
				string[] dnsStrings = clientDef.DnsStrings;
				for (int num3 = 0; num3 < dnsStrings.Length; num3++)
				{
					string text4 = dnsStrings[num3].ToLowerInvariant();
					if (text3.Contains(text4, (StringComparison)4))
					{
						if (!val5.ContainsKey(clientDef))
						{
							val5[clientDef] = 0;
						}
						ClientDef clientDef2 = clientDef;
						int num4 = val5[clientDef2];
						val5[clientDef2] = num4 + 1;
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			C.W((ConsoleColor)5, "Failed to read DNS cache: " + ex.Message);
		}
		if (val.Count > 0)
		{
			ClientDef[] array3 = Enumerable.ToArray<ClientDef>(Enumerable.Where<ClientDef>((System.Collections.Generic.IEnumerable<ClientDef>)Clients, (Func<ClientDef, bool>)((ClientDef c) => c.Mode == ScanMode.Javaw || c.Mode == ScanMode.Both)));
			List<ValueTuple<byte[], ClientDef, string>> val6 = new List<ValueTuple<byte[], ClientDef, string>>();
			ClientDef[] array2 = array3;
			foreach (ClientDef clientDef3 in array2)
			{
				string[] dnsStrings = clientDef3.JavawStrings;
				foreach (string text5 in dnsStrings)
				{
					val6.Add(new ValueTuple<byte[], ClientDef, string>(Encoding.UTF8.GetBytes(text5), clientDef3, text5));
					val6.Add(new ValueTuple<byte[], ClientDef, string>(Encoding.Unicode.GetBytes(text5), clientDef3, text5));
				}
			}
			List<ValueTuple<byte[], string, bool>> val7 = Enumerable.ToList<ValueTuple<byte[], string, bool>>(Enumerable.Select<string, ValueTuple<byte[], string, bool>>(Enumerable.Distinct<string>((System.Collections.Generic.IEnumerable<string>)GenericFlags), (Func<string, ValueTuple<byte[], string, bool>>)((string f) => new ValueTuple<byte[], string, bool>(Encoding.UTF8.GetBytes(f), f, ExactMatchGenericFlags.Contains(f)))));
			Enumerator<Process> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Process current = enumerator.Current;
					try
					{
						_pbLine = -1;
						_pbDone = false;
						Console.CursorVisible = false;
						ValueTuple<Dictionary<ClientDef, int>, Dictionary<string, int>> val8 = ScanMemoryCombined(current.Id, val6, val7, DrawProgressBar);
						Dictionary<ClientDef, int> item = val8.Item1;
						Dictionary<string, int> item2 = val8.Item2;
						Console.CursorVisible = true;
						Console.WriteLine();
						if (item.Count > 0)
						{
							if (!val2.ContainsKey(current.Id))
							{
								val2[current.Id] = new Dictionary<ClientDef, int>();
							}
							Enumerator<ClientDef, int> enumerator2 = item.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									KeyValuePair<ClientDef, int> current2 = enumerator2.Current;
									if (!val2[current.Id].ContainsKey(current2.Key))
									{
										val2[current.Id][current2.Key] = 0;
									}
									Dictionary<ClientDef, int> val9 = val2[current.Id];
									ClientDef clientDef2 = current2.Key;
									val9[clientDef2] += current2.Value;
								}
							}
							finally
							{
								((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
						if (item2.Count <= 0)
						{
							continue;
						}
						if (!val3.ContainsKey(current.Id))
						{
							val3[current.Id] = new Dictionary<string, int>();
						}
						Enumerator<string, int> enumerator3 = item2.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								KeyValuePair<string, int> current3 = enumerator3.Current;
								if (!val3[current.Id].ContainsKey(current3.Key))
								{
									val3[current.Id][current3.Key] = 0;
								}
								Dictionary<string, int> val10 = val3[current.Id];
								string key = current3.Key;
								val10[key] += current3.Value;
							}
						}
						finally
						{
							((System.IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
						}
						HashSet<string> likelyChatNicknameFlags = GetLikelyChatNicknameFlags((System.Collections.Generic.IEnumerable<string>)item2.Keys, Enumerable.Select<Process, int>((System.Collections.Generic.IEnumerable<Process>)val, (Func<Process, int>)((Process p) => p.Id)));
						if (likelyChatNicknameFlags.Count <= 0)
						{
							continue;
						}
						if (!val4.ContainsKey(current.Id))
						{
							val4[current.Id] = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.OrdinalIgnoreCase);
						}
						Enumerator<string> enumerator4 = likelyChatNicknameFlags.GetEnumerator();
						try
						{
							while (enumerator4.MoveNext())
							{
								string current4 = enumerator4.Current;
								val4[current.Id].Add(current4);
							}
						}
						finally
						{
							((System.IDisposable)enumerator4/*cast due to .constrained prefix*/).Dispose();
						}
					}
					catch (System.Exception ex2)
					{
						Console.CursorVisible = true;
						C.W((ConsoleColor)5, $"Warning: Could not scan PID {current.Id}: {ex2.Message}");
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		HashSet<int> val11 = new HashSet<int>(Enumerable.Concat<int>((System.Collections.Generic.IEnumerable<int>)val2.Keys, (System.Collections.Generic.IEnumerable<int>)val3.Keys));
		bool flag2 = val11.Count > 0;
		bool flag3 = val5.Count > 0;
		flag = flag2 || flag3;
		if (flag)
		{
			if (flag2)
			{
				Console.WriteLine();
				C.W((ConsoleColor)5, "Javaw Scan");
				Console.WriteLine();
				Enumerator<int> enumerator5 = val11.GetEnumerator();
				try
				{
					while (enumerator5.MoveNext())
					{
						int current5 = enumerator5.Current;
						bool num5 = val2.ContainsKey(current5) && val2[current5].Count > 0;
						bool flag4 = val3.ContainsKey(current5) && val3[current5].Count > 0;
						if (num5)
						{
							C.W((ConsoleColor)8, "=== CLIENT FLAGS ===");
							Enumerator<ClientDef, int> enumerator2 = val2[current5].GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									KeyValuePair<ClientDef, int> current6 = enumerator2.Current;
									ClientDef key2 = current6.Key;
									int value = current6.Value;
									string text6 = ((value == 1) ? "1 time" : $"{value} times");
									C.W((ConsoleColor)13, "[!] ", false);
									C.W(key2.StringColor, key2.Name + " ", false);
									C.W((ConsoleColor)8, "found (" + text6 + ")");
								}
							}
							finally
							{
								((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
							Console.WriteLine();
						}
						if (!flag4)
						{
							continue;
						}
						C.W((ConsoleColor)8, "=== GENERIC FLAGS ===");
						bool flag5 = val4.ContainsKey(current5);
						System.Collections.Generic.IEnumerator<KeyValuePair<string, int>> enumerator6 = ((System.Collections.Generic.IEnumerable<KeyValuePair<string, int>>)Enumerable.OrderBy<KeyValuePair<string, int>, string>((System.Collections.Generic.IEnumerable<KeyValuePair<string, int>>)val3[current5], (Func<KeyValuePair<string, int>, string>)((KeyValuePair<string, int> x) => x.Key), (IComparer<string>)(object)StringComparer.OrdinalIgnoreCase)).GetEnumerator();
						try
						{
							while (((System.Collections.IEnumerator)enumerator6).MoveNext())
							{
								KeyValuePair<string, int> current7 = enumerator6.Current;
								string text7 = ((current7.Value == 1) ? "1 time" : $"{current7.Value} times");
								bool flag6 = flag5 && val4[current5].Contains(current7.Key);
								C.W((ConsoleColor)3, "[~] ", false);
								C.W((ConsoleColor)15, current7.Key + " module ", false);
								C.W((ConsoleColor)8, "found (" + text7 + ")", !flag6);
								if (flag6)
								{
									C.W((ConsoleColor)14, " ?\ufe0f possible false positive: chat/nickname (found in latest.log)");
								}
							}
						}
						finally
						{
							((System.IDisposable)enumerator6)?.Dispose();
						}
						Console.WriteLine();
					}
				}
				finally
				{
					((System.IDisposable)enumerator5/*cast due to .constrained prefix*/).Dispose();
				}
			}
			if (flag3)
			{
				Console.WriteLine();
				C.W((ConsoleColor)5, "DNS Cache Scan");
				Console.WriteLine();
				C.W((ConsoleColor)8, "=== CLIENT FLAGS ===");
				Enumerator<ClientDef, int> enumerator2 = val5.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<ClientDef, int> current8 = enumerator2.Current;
						ClientDef key3 = current8.Key;
						int value2 = current8.Value;
						string text8 = ((value2 == 1) ? "1 time" : $"{value2} times");
						C.W((ConsoleColor)13, "[!] ", false);
						C.W(key3.StringColor, key3.Name + " ", false);
						C.W((ConsoleColor)8, "found (" + text8 + ")");
					}
				}
				finally
				{
					((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
				Console.WriteLine();
			}
		}
		Console.WriteLine();
		if (!flag)
		{
			C.W((ConsoleColor)10, "[ CLEAN ] Javaw & DNS Cache Clean");
		}
		Console.WriteLine();
		Console.WriteLine();
		C.W((ConsoleColor)15, "Run JournalTrace to check USN Journal? (Y/N): ", false);
		ConsoleKeyInfo val12 = Console.ReadKey();
		Console.WriteLine();
		if ((int)((ConsoleKeyInfo)(ref val12)).Key == 89)
		{
			try
			{
				string text9 = Path.Combine(Path.GetTempPath(), "JournalTraceTool");
				if (!Directory.Exists(text9))
				{
					Directory.CreateDirectory(text9);
				}
				string text10 = Path.Combine(text9, "JournalTrace.exe");
				if (!File.Exists(text10))
				{
					Console.WriteLine();
					C.W((ConsoleColor)5, "Downloading JournalTrace.exe... ", false);
					using HttpClient httpClient = new HttpClient();
					byte[] result = httpClient.GetByteArrayAsync("https://github.com/spokwn/JournalTrace/releases/latest/download/JournalTrace.exe").GetAwaiter().GetResult();
					File.WriteAllBytes(text10, result);
					C.W((ConsoleColor)15, "? Done");
				}
				Console.WriteLine();
				C.W((ConsoleColor)15, "Launching JournalTrace...");
				Console.WriteLine();
				Process obj = Process.Start(new ProcessStartInfo
				{
					FileName = text10,
					WorkingDirectory = text9,
					UseShellExecute = true,
					Verb = "runas"
				});
				C.W((ConsoleColor)5, "JournalTrace is running - filter by .jar to find replace mods.");
				Console.WriteLine();
				if (obj != null)
				{
					obj.WaitForExit();
				}
				Console.WriteLine();
			}
			catch (Win32Exception)
			{
				Console.WriteLine();
				C.W((ConsoleColor)5, "Administrator privileges required for JournalTrace!");
				Console.WriteLine();
			}
			catch (System.Exception ex4)
			{
				Console.WriteLine();
				C.W((ConsoleColor)5, "Error: " + ex4.Message);
				Console.WriteLine();
			}
		}
		else
		{
			Console.WriteLine();
		}
		PrintFooter();
	}

	private static bool IsJavaIdentifierChar(byte P_0)
	{
		if ((P_0 < 65 || P_0 > 90) && (P_0 < 97 || P_0 > 122) && (P_0 < 48 || P_0 > 57) && P_0 != 46 && P_0 != 47 && P_0 != 95 && P_0 != 45 && P_0 != 36)
		{
			return P_0 == 64;
		}
		return true;
	}

	private static ValueTuple<Dictionary<ClientDef, int>, Dictionary<string, int>> ScanMemoryCombined(int P_0, List<ValueTuple<byte[], ClientDef, string>> P_1, List<ValueTuple<byte[], string, bool>> P_2, Action<double> P_3)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ClientDef, int> val = new Dictionary<ClientDef, int>();
		Dictionary<string, int> val2 = new Dictionary<string, int>();
		nint num = OpenProcess(1040u, false, P_0);
		if (num == (nint)System.IntPtr.Zero)
		{
			return new ValueTuple<Dictionary<ClientDef, int>, Dictionary<string, int>>(val, val2);
		}
		byte[] array = ArrayPool<byte>.Shared.Rent(4194304);
		try
		{
			AhoCorasick ahoCorasick = new AhoCorasick();
			int count = P_1.Count;
			for (int i = 0; i < count; i++)
			{
				ahoCorasick.Add(P_1[i].Item1, i);
			}
			for (int j = 0; j < P_2.Count; j++)
			{
				ahoCorasick.Add(P_2[j].Item1, count + j);
			}
			ahoCorasick.Build();
			int num2 = count + P_2.Count;
			long num3;
			List<MBI> readableRegions = GetReadableRegions(num, out num3);
			long num4 = 0L;
			long num5 = 0L;
			Enumerator<MBI> enumerator = readableRegions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					MBI current = enumerator.Current;
					if (val.Count + val2.Count == num2)
					{
						break;
					}
					long num6 = ((System.IntPtr)current.RegionSize).ToInt64();
					long num7 = 0L;
					while (num7 < num6 && val.Count + val2.Count != num2)
					{
						int num8 = (int)Math.Min(4194304L, num6 - num7);
						nint num9 = new System.IntPtr(((System.IntPtr)current.BaseAddress).ToInt64() + num7);
						if (ReadProcessMemory(num, num9, array, num8, out var num10) && num10 > 0)
						{
							num4 += num10;
							long tickCount = Environment.TickCount64;
							if (P_3 != null && tickCount - num5 >= 120)
							{
								P_3.Invoke((double)num4 / (double)num3);
								num5 = tickCount;
							}
							Enumerator<ValueTuple<int, int>> enumerator2 = ahoCorasick.Search(array, num10).GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									ValueTuple<int, int> current2 = enumerator2.Current;
									int item = current2.Item1;
									int item2 = current2.Item2;
									int k;
									if (item < count)
									{
										int num11 = P_1[item].Item1.Length;
										int num12 = item2 - num11 + 1;
										bool num13 = num12 <= 0 || !IsJavaIdentifierChar(array[num12 - 1]);
										bool flag = item2 + 1 >= num10 || !IsJavaIdentifierChar(array[item2 + 1]);
										if (!num13 || !flag)
										{
											continue;
										}
										string item3 = P_1[item].Item3;
										bool flag2 = false;
										string[] vanillaPackages = VanillaPackages;
										foreach (string text in vanillaPackages)
										{
											if (item3.StartsWith(text, (StringComparison)5))
											{
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											ClientDef item4 = P_1[item].Item2;
											if (!val.ContainsKey(item4))
											{
												val[item4] = 0;
											}
											ClientDef clientDef = item4;
											k = val[clientDef];
											val[clientDef] = k + 1;
										}
										continue;
									}
									int num14 = item - count;
									ValueTuple<byte[], string, bool> val3 = P_2[num14];
									if (val3.Item3)
									{
										int num15 = val3.Item1.Length;
										int num16 = item2 - num15 + 1;
										bool num17 = num16 <= 0 || !IsJavaIdentifierChar(array[num16 - 1]);
										bool flag3 = item2 + 1 >= num10 || !IsJavaIdentifierChar(array[item2 + 1]);
										if (!num17 || !flag3)
										{
											continue;
										}
									}
									string item5 = val3.Item2;
									if (!val2.ContainsKey(item5))
									{
										val2[item5] = 0;
									}
									string text2 = item5;
									k = val2[text2];
									val2[text2] = k + 1;
								}
							}
							finally
							{
								((System.IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
						num7 += num8;
						Thread.Sleep(0);
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			P_3?.Invoke(1.0);
		}
		catch
		{
		}
		finally
		{
			CloseHandle(num);
			ArrayPool<byte>.Shared.Return(array, false);
		}
		return new ValueTuple<Dictionary<ClientDef, int>, Dictionary<string, int>>(val, val2);
	}

	private static bool TryQueryObjectTypeName(nint P_0, int P_1, out string P_2)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		string result = null;
		try
		{
			System.Threading.Tasks.Task.Run((Action)delegate
			{
				nint num = Marshal.AllocHGlobal(4096);
				try
				{
					if (NtQueryObject(P_0, 2, num, 4096, out var _) == 0)
					{
						UNICODE_STRING uNICODE_STRING = Marshal.PtrToStructure<UNICODE_STRING>((System.IntPtr)num);
						if (uNICODE_STRING.Buffer != (nint)System.IntPtr.Zero && uNICODE_STRING.Length > 0)
						{
							result = Marshal.PtrToStringUni((System.IntPtr)uNICODE_STRING.Buffer, uNICODE_STRING.Length / 2);
						}
					}
				}
				catch
				{
				}
				finally
				{
					Marshal.FreeHGlobal((System.IntPtr)num);
				}
			}).Wait(P_1);
		}
		catch
		{
		}
		P_2 = result;
		return !string.IsNullOrEmpty(result);
	}

	private static bool TryQueryObjectName(nint P_0, int P_1, out string P_2)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		string result = null;
		try
		{
			System.Threading.Tasks.Task.Run((Action)delegate
			{
				int num = 4096;
				nint num2 = Marshal.AllocHGlobal(num);
				try
				{
					int num4;
					int num3 = NtQueryObject(P_0, 1, num2, num, out num4);
					if (num3 == -1073741820 && num4 > 0)
					{
						Marshal.FreeHGlobal((System.IntPtr)num2);
						num = num4 + 16;
						num2 = Marshal.AllocHGlobal(num);
						num3 = NtQueryObject(P_0, 1, num2, num, out num4);
					}
					if (num3 == 0)
					{
						UNICODE_STRING uNICODE_STRING = Marshal.PtrToStructure<UNICODE_STRING>((System.IntPtr)num2);
						if (uNICODE_STRING.Buffer != (nint)System.IntPtr.Zero && uNICODE_STRING.Length > 0)
						{
							result = Marshal.PtrToStringUni((System.IntPtr)uNICODE_STRING.Buffer, uNICODE_STRING.Length / 2);
						}
					}
				}
				catch
				{
				}
				finally
				{
					Marshal.FreeHGlobal((System.IntPtr)num2);
				}
			}).Wait(P_1);
		}
		catch
		{
		}
		P_2 = result;
		return !string.IsNullOrEmpty(result);
	}

	private static string ConvertNtPathToDosPath(string P_0)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		try
		{
			string[] logicalDrives = Environment.GetLogicalDrives();
			for (int i = 0; i < logicalDrives.Length; i++)
			{
				string text = logicalDrives[i].TrimEnd('\\');
				StringBuilder val = new StringBuilder(1024);
				if (QueryDosDevice(text, val, val.Capacity) != 0)
				{
					string text2 = ((object)val).ToString();
					if (!string.IsNullOrEmpty(text2) && P_0.StartsWith(text2, (StringComparison)5) && P_0.Length > text2.Length)
					{
						return text + P_0.Substring(text2.Length);
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static List<string> FindLatestLogPathsViaHandles(System.Collections.Generic.IEnumerable<int> P_0)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		List<string> val = new List<string>();
		HashSet<int> val2 = new HashSet<int>(P_0);
		if (val2.Count == 0)
		{
			return val;
		}
		nint num = System.IntPtr.Zero;
		int num2 = 1048576;
		Dictionary<int, nint> val3 = new Dictionary<int, nint>();
		try
		{
			int num3 = 0;
			int num4;
			do
			{
				if (num != (nint)System.IntPtr.Zero)
				{
					Marshal.FreeHGlobal((System.IntPtr)num);
					num = System.IntPtr.Zero;
				}
				num = Marshal.AllocHGlobal(num2);
				num4 = NtQuerySystemInformation(64, num, num2, out var num5);
				if (num4 != -1073741820)
				{
					break;
				}
				num2 = Math.Max(num2 * 2, num5 + 65536);
				num3++;
			}
			while (num3 < 10);
			if (num4 != 0 || num == (nint)System.IntPtr.Zero)
			{
				return val;
			}
			long num6 = (long)Marshal.ReadIntPtr((System.IntPtr)num);
			int num7 = Marshal.SizeOf(typeof(SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX));
			nint num8 = System.IntPtr.Add((System.IntPtr)num, 8 * 2);
			nint currentProcess = GetCurrentProcess();
			nint num12 = default(nint);
			for (long num9 = 0L; num9 < num6; num9++)
			{
				nint num10 = System.IntPtr.Add((System.IntPtr)num8, (int)(num9 * num7));
				SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX sYSTEM_HANDLE_TABLE_ENTRY_INFO_EX;
				try
				{
					sYSTEM_HANDLE_TABLE_ENTRY_INFO_EX = Marshal.PtrToStructure<SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX>((System.IntPtr)num10);
				}
				catch
				{
					break;
				}
				int num11 = (int)((System.IntPtr)sYSTEM_HANDLE_TABLE_ENTRY_INFO_EX.UniqueProcessId).ToInt64();
				if (!val2.Contains(num11))
				{
					continue;
				}
				if (!val3.TryGetValue(num11, ref num12))
				{
					num12 = (val3[num11] = OpenProcess(64u, false, num11));
				}
				if (num12 == (nint)System.IntPtr.Zero || !DuplicateHandle(num12, sYSTEM_HANDLE_TABLE_ENTRY_INFO_EX.HandleValue, currentProcess, out var num14, 0u, false, 2u))
				{
					continue;
				}
				try
				{
					if (TryQueryObjectTypeName(num14, 100, out var text) && string.Equals(text, "File", (StringComparison)5) && TryQueryObjectName(num14, 150, out var text2) && !string.IsNullOrEmpty(text2) && text2.EndsWith("latest.log", (StringComparison)5))
					{
						string text3 = ConvertNtPathToDosPath(text2);
						if (!string.IsNullOrEmpty(text3))
						{
							val.Add(text3);
						}
					}
				}
				finally
				{
					CloseHandle(num14);
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (num != (nint)System.IntPtr.Zero)
			{
				Marshal.FreeHGlobal((System.IntPtr)num);
			}
			Enumerator<int, nint> enumerator = val3.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, nint> current = enumerator.Current;
					if (current.Value != (nint)System.IntPtr.Zero)
					{
						CloseHandle(current.Value);
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		return Enumerable.ToList<string>(Enumerable.Distinct<string>((System.Collections.Generic.IEnumerable<string>)val, (IEqualityComparer<string>)(object)StringComparer.OrdinalIgnoreCase));
	}

	private static List<string> FindCandidateLatestLogs()
	{
		List<string> candidates = new List<string>();
		string folderPath = Environment.GetFolderPath((SpecialFolder)26);
		string folderPath2 = Environment.GetFolderPath((SpecialFolder)40);
		string folderPath3 = Environment.GetFolderPath((SpecialFolder)5);
		AddIfExists(Path.Combine(folderPath, ".minecraft", "logs", "latest.log"));
		AddIfExists(Path.Combine(folderPath, ".lunarclient", "logs", "latest.log"));
		AddIfExists(Path.Combine(folderPath2, ".lunarclient", "logs", "latest.log"));
		string[] array = new string[2]
		{
			Path.Combine(folderPath, ".lunarclient", "offline"),
			Path.Combine(folderPath2, ".lunarclient", "offline")
		};
		foreach (string text in array)
		{
			try
			{
				if (!Directory.Exists(text))
				{
					continue;
				}
				System.Collections.Generic.IEnumerator<string> enumerator = Directory.EnumerateDirectories(text).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator).MoveNext())
					{
						AddIfExists(Path.Combine(enumerator.Current, "logs", "latest.log"));
					}
				}
				finally
				{
					((System.IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
			}
		}
		AddIfExists(Path.Combine(folderPath, "Badlion Client", "logs", "latest.log"));
		AddIfExists(Path.Combine(new string[5] { folderPath, ".minecraft", "Badlion Client", "logs", "latest.log" }));
		ScanInstancesDir(Path.Combine(folderPath3, "curseforge", "minecraft", "Instances"), "logs");
		ScanInstancesDir(Path.Combine(folderPath, "PrismLauncher", "instances"), Path.Combine(".minecraft", "logs"));
		ScanInstancesDir(Path.Combine(folderPath, ".multimc", "instances"), Path.Combine(".minecraft", "logs"));
		return candidates;
		[CompilerGenerated]
		void AddIfExists(string P_0)
		{
			try
			{
				if (File.Exists(P_0))
				{
					candidates.Add(P_0);
				}
			}
			catch
			{
			}
		}
		[CompilerGenerated]
		void ScanInstancesDir(string P_0, string P_1)
		{
			try
			{
				if (!Directory.Exists(P_0))
				{
					return;
				}
				System.Collections.Generic.IEnumerator<string> enumerator2 = Directory.EnumerateDirectories(P_0).GetEnumerator();
				try
				{
					while (((System.Collections.IEnumerator)enumerator2).MoveNext())
					{
						AddIfExists(Path.Combine(enumerator2.Current, P_1, "latest.log"));
					}
				}
				finally
				{
					((System.IDisposable)enumerator2)?.Dispose();
				}
			}
			catch
			{
			}
		}
	}

	private static string GetLogContextBlob(System.Collections.Generic.IEnumerable<int> P_0)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		if (_logContextLoaded)
		{
			return _logContextBlobCache;
		}
		_logContextLoaded = true;
		try
		{
			List<string> val = FindLatestLogPathsViaHandles(P_0);
			if (val.Count == 0)
			{
				val = FindCandidateLatestLogs();
			}
			if (val.Count == 0)
			{
				return null;
			}
			string text = null;
			System.DateTime dateTime = System.DateTime.MinValue;
			Enumerator<string> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					try
					{
						System.DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(current);
						if (lastWriteTimeUtc > dateTime)
						{
							dateTime = lastWriteTimeUtc;
							text = current;
						}
					}
					catch
					{
					}
				}
			}
			finally
			{
				((System.IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			if (text == null)
			{
				return null;
			}
			_logContextPathUsed = text;
			StringBuilder val2 = new StringBuilder();
			FileStream val3 = new FileStream(text, (FileMode)3, (FileAccess)1, (FileShare)7);
			try
			{
				StreamReader val4 = new StreamReader((Stream)(object)val3, Encoding.UTF8);
				try
				{
					string text2;
					while ((text2 = ((TextReader)val4).ReadLine()) != null)
					{
						if (text2.IndexOf("[CHAT]", (StringComparison)5) >= 0 || text2.IndexOf("joined the game", (StringComparison)5) >= 0 || text2.IndexOf("left the game", (StringComparison)5) >= 0 || text2.IndexOf("UUID of player", (StringComparison)5) >= 0)
						{
							val2.AppendLine(text2);
						}
					}
				}
				finally
				{
					((System.IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				((System.IDisposable)val3)?.Dispose();
			}
			_logContextBlobCache = ((val2.Length > 0) ? ((object)val2).ToString() : null);
			return _logContextBlobCache;
		}
		catch
		{
			return null;
		}
	}

	private static HashSet<string> GetLikelyChatNicknameFlags(System.Collections.Generic.IEnumerable<string> P_0, System.Collections.Generic.IEnumerable<int> P_1)
	{
		HashSet<string> val = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.OrdinalIgnoreCase);
		string logContextBlob = GetLogContextBlob(P_1);
		if (string.IsNullOrEmpty(logContextBlob))
		{
			return val;
		}
		System.Collections.Generic.IEnumerator<string> enumerator = P_0.GetEnumerator();
		try
		{
			while (((System.Collections.IEnumerator)enumerator).MoveNext())
			{
				string current = enumerator.Current;
				if (logContextBlob.IndexOf(current, (StringComparison)5) >= 0)
				{
					val.Add(current);
				}
			}
			return val;
		}
		finally
		{
			((System.IDisposable)enumerator)?.Dispose();
		}
	}

	private static string ReadDnsCache()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (DnsGetCacheDataTable(out var num) == 0 && num != (nint)System.IntPtr.Zero)
		{
			StringBuilder val = new StringBuilder();
			nint num2 = num;
			while (num2 != (nint)System.IntPtr.Zero)
			{
				DNS_CACHE_ENTRY dNS_CACHE_ENTRY = Marshal.PtrToStructure<DNS_CACHE_ENTRY>((System.IntPtr)num2);
				if (!string.IsNullOrEmpty(dNS_CACHE_ENTRY.pszName))
				{
					val.AppendLine(dNS_CACHE_ENTRY.pszName);
				}
				num2 = dNS_CACHE_ENTRY.pNext;
			}
			DnsFree(num, 0);
			return ((object)val).ToString();
		}
		return ReadDnsCacheViaIpconfig();
	}

	private static string ReadDnsCacheViaIpconfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		Process val = Process.Start(new ProcessStartInfo("ipconfig", "/displaydns")
		{
			RedirectStandardOutput = true,
			UseShellExecute = false,
			CreateNoWindow = true,
			StandardOutputEncoding = Encoding.GetEncoding(Console.OutputEncoding.CodePage)
		});
		try
		{
			string result = ((TextReader)val.StandardOutput).ReadToEnd();
			val.WaitForExit();
			return result;
		}
		finally
		{
			((System.IDisposable)val)?.Dispose();
		}
	}

	private static List<MBI> GetReadableRegions(nint P_0, out long P_1)
	{
		List<MBI> val = new List<MBI>();
		P_1 = 0L;
		nint num = System.IntPtr.Zero;
		int num2 = Marshal.SizeOf(typeof(MBI));
		MBI mBI;
		while (VirtualQueryEx(P_0, num, out mBI, (uint)num2) != 0)
		{
			bool num3 = mBI.State == 4096;
			bool flag = (mBI.Protect & 0x66) != 0;
			if (num3 && flag)
			{
				long num4 = ((System.IntPtr)mBI.RegionSize).ToInt64();
				if (num4 > 0)
				{
					val.Add(mBI);
					P_1 += num4;
				}
			}
			num = new System.IntPtr(((System.IntPtr)mBI.BaseAddress).ToInt64() + ((System.IntPtr)mBI.RegionSize).ToInt64());
		}
		return val;
	}

	private static bool IsAdmin()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole((WindowsBuiltInRole)544);
		}
		catch
		{
			return false;
		}
	}

	private static void DrawProgressBar(double pct)
	{
		if (!_pbDone)
		{
			int num = 42;
			int num2 = (int)((double)num * pct);
			if (_pbLine == -1)
			{
				_pbLine = Console.CursorTop;
			}
			Console.SetCursorPosition(0, _pbLine);
			Console.ForegroundColor = (ConsoleColor)5;
			Console.Write("  Scanning  ▐");
			Console.Write(new string('█', num2));
			Console.Write(new string('░', num - num2));
			Console.Write($"  {pct * 100.0,3:F0}%  ");
			Console.ResetColor();
			if (pct >= 1.0)
			{
				Console.SetCursorPosition(0, _pbLine + 1);
				_pbDone = true;
				_pbLine = -1;
			}
		}
	}

	private static void PrintBanner()
	{
		Console.ForegroundColor = (ConsoleColor)5;
		Console.WriteLine("\r\n ███╗   ███╗███████╗ ██████╗ ██╗    ██╗\r\n ████╗ ████║██╔════╝██╔═══██╗██║    ██║\r\n ██╔████╔██║█████╗  ██║   ██║██║ █╗ ██║\r\n ██║╚██╔╝██║██╔══╝  ██║   ██║██║███╗██║\r\n ██║ ╚═╝ ██║███████╗╚██████╔╝╚███╔███╔╝\r\n ╚═╝     ╚═╝╚══════╝ ╚═════╝  ╚══╝╚══╝\r\n  ██████╗██╗     ██╗███████╗███╗   ██╗████████╗\r\n ██╔════╝██║     ██║██╔════╝████╗  ██║╚══██╔══╝\r\n ██║     ██║     ██║█████╗  ██╔██╗ ██║   ██║   \r\n ██║     ██║     ██║██╔══╝  ██║╚██╗██║   ██║   \r\n ╚██████╗███████╗██║███████╗██║ ╚████║   ██║   \r\n  ╚═════╝╚══════╝╚═╝╚══════╝╚═╝  ╚═══╝   ╚═╝  \r\n ███████╗██╗   ██╗ ██████╗██╗  ██╗███████╗██████╗\r\n ██╔════╝██║   ██║██╔════╝██║ ██╔╝██╔════╝██╔══██╗\r\n █████╗  ██║   ██║██║     █████╔╝ █████╗  ██████╔╝\r\n ██╔══╝  ██║   ██║██║     ██╔═██╗ ██╔══╝  ██╔══██╗\r\n ██║     ╚██████╔╝╚██████╗██║  ██╗███████╗██║  ██║\r\n ╚═╝      ╚═════╝  ╚═════╝╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝\r\n");
		Console.ResetColor();
		Console.ForegroundColor = (ConsoleColor)5;
		Console.WriteLine("                       \\    /\\");
		Console.WriteLine("                        )  ( ')");
		Console.WriteLine("                       (  /  )");
		Console.WriteLine("                        \\(__)|");
		Console.WriteLine();
		Console.WriteLine("                Made with  by Tonynoh");
		Console.WriteLine();
		Console.ResetColor();
	}

	private static void PrintFooter()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Console.WriteLine();
		C.W((ConsoleColor)15, "\ud83d\udca4  Created by Tonynoh");
		C.W((ConsoleColor)15, "\ud83d\udcac  Discord:  tonyboy90_");
		C.W((ConsoleColor)15, "\ud83d\udd17  GitHub:   MeowTonynoh");
		C.W((ConsoleColor)15, "\ud83c\udfa5  YouTube:  tonynoh-07");
		Console.WriteLine();
		C.W((ConsoleColor)5, "Press any key to exit...");
		Console.ReadKey();
	}

	static Program()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1016: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_114e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1192: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11de: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_122a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1232: Unknown result type (might be due to invalid IL or missing references)
		//IL_1276: Unknown result type (might be due to invalid IL or missing references)
		//IL_127e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1316: Unknown result type (might be due to invalid IL or missing references)
		//IL_135a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1362: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_143e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1446: Unknown result type (might be due to invalid IL or missing references)
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1492: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14de: Unknown result type (might be due to invalid IL or missing references)
		//IL_1522: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Unknown result type (might be due to invalid IL or missing references)
		//IL_156e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1576: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1606: Unknown result type (might be due to invalid IL or missing references)
		//IL_160e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1652: Unknown result type (might be due to invalid IL or missing references)
		//IL_165a: Unknown result type (might be due to invalid IL or missing references)
		//IL_169e: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1736: Unknown result type (might be due to invalid IL or missing references)
		//IL_173e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1782: Unknown result type (might be due to invalid IL or missing references)
		//IL_178a: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1822: Unknown result type (might be due to invalid IL or missing references)
		//IL_1866: Unknown result type (might be due to invalid IL or missing references)
		//IL_186e: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1906: Unknown result type (might be due to invalid IL or missing references)
		//IL_194a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1952: Unknown result type (might be due to invalid IL or missing references)
		//IL_1996: Unknown result type (might be due to invalid IL or missing references)
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2036: Unknown result type (might be due to invalid IL or missing references)
		//IL_203e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2082: Unknown result type (might be due to invalid IL or missing references)
		//IL_208a: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_211a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2122: Unknown result type (might be due to invalid IL or missing references)
		//IL_2166: Unknown result type (might be due to invalid IL or missing references)
		//IL_216e: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2206: Unknown result type (might be due to invalid IL or missing references)
		//IL_224a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2252: Unknown result type (might be due to invalid IL or missing references)
		//IL_2296: Unknown result type (might be due to invalid IL or missing references)
		//IL_229e: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_232e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2336: Unknown result type (might be due to invalid IL or missing references)
		//IL_237a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2382: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2412: Unknown result type (might be due to invalid IL or missing references)
		//IL_241a: Unknown result type (might be due to invalid IL or missing references)
		//IL_245e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2466: Unknown result type (might be due to invalid IL or missing references)
		//IL_24aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2542: Unknown result type (might be due to invalid IL or missing references)
		//IL_254a: Unknown result type (might be due to invalid IL or missing references)
		//IL_258e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2596: Unknown result type (might be due to invalid IL or missing references)
		//IL_25da: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2626: Unknown result type (might be due to invalid IL or missing references)
		//IL_262e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2672: Unknown result type (might be due to invalid IL or missing references)
		//IL_267a: Unknown result type (might be due to invalid IL or missing references)
		//IL_26be: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_270a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2712: Unknown result type (might be due to invalid IL or missing references)
		//IL_2756: Unknown result type (might be due to invalid IL or missing references)
		//IL_275e: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2840: Unknown result type (might be due to invalid IL or missing references)
		//IL_2848: Unknown result type (might be due to invalid IL or missing references)
		//IL_288f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2897: Unknown result type (might be due to invalid IL or missing references)
		//IL_28de: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_292d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2935: Unknown result type (might be due to invalid IL or missing references)
		//IL_297c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2984: Unknown result type (might be due to invalid IL or missing references)
		//IL_29cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f61: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3046: Unknown result type (might be due to invalid IL or missing references)
		//IL_304e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3095: Unknown result type (might be due to invalid IL or missing references)
		//IL_309d: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3133: Unknown result type (might be due to invalid IL or missing references)
		//IL_313b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3182: Unknown result type (might be due to invalid IL or missing references)
		//IL_318a: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3220: Unknown result type (might be due to invalid IL or missing references)
		//IL_3228: Unknown result type (might be due to invalid IL or missing references)
		//IL_326f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3277: Unknown result type (might be due to invalid IL or missing references)
		//IL_32be: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_330d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3315: Unknown result type (might be due to invalid IL or missing references)
		//IL_335c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3364: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_33fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3402: Unknown result type (might be due to invalid IL or missing references)
		//IL_3449: Unknown result type (might be due to invalid IL or missing references)
		//IL_3451: Unknown result type (might be due to invalid IL or missing references)
		//IL_3498: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_34ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_3536: Unknown result type (might be due to invalid IL or missing references)
		//IL_353e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3585: Unknown result type (might be due to invalid IL or missing references)
		//IL_358d: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_35dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3623: Unknown result type (might be due to invalid IL or missing references)
		//IL_362b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3672: Unknown result type (might be due to invalid IL or missing references)
		//IL_367a: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3710: Unknown result type (might be due to invalid IL or missing references)
		//IL_3718: Unknown result type (might be due to invalid IL or missing references)
		//IL_375f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3767: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_37fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3805: Unknown result type (might be due to invalid IL or missing references)
		//IL_384c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3854: Unknown result type (might be due to invalid IL or missing references)
		//IL_389b: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3939: Unknown result type (might be due to invalid IL or missing references)
		//IL_3941: Unknown result type (might be due to invalid IL or missing references)
		//IL_3988: Unknown result type (might be due to invalid IL or missing references)
		//IL_3990: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_39df: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_3de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4003: Unknown result type (might be due to invalid IL or missing references)
		//IL_400b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4052: Unknown result type (might be due to invalid IL or missing references)
		//IL_405a: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_40f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_40f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_413f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4147: Unknown result type (might be due to invalid IL or missing references)
		//IL_418e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4196: Unknown result type (might be due to invalid IL or missing references)
		//IL_41dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_41e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_422c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4234: Unknown result type (might be due to invalid IL or missing references)
		//IL_427b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4283: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4319: Unknown result type (might be due to invalid IL or missing references)
		//IL_4321: Unknown result type (might be due to invalid IL or missing references)
		//IL_4368: Unknown result type (might be due to invalid IL or missing references)
		//IL_4370: Unknown result type (might be due to invalid IL or missing references)
		//IL_43b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_43bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4406: Unknown result type (might be due to invalid IL or missing references)
		//IL_440e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4455: Unknown result type (might be due to invalid IL or missing references)
		//IL_445d: Unknown result type (might be due to invalid IL or missing references)
		//IL_44a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_44f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_44fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4542: Unknown result type (might be due to invalid IL or missing references)
		//IL_454a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4591: Unknown result type (might be due to invalid IL or missing references)
		//IL_4599: Unknown result type (might be due to invalid IL or missing references)
		//IL_45e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_45e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_462f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4637: Unknown result type (might be due to invalid IL or missing references)
		//IL_467e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4686: Unknown result type (might be due to invalid IL or missing references)
		//IL_46cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_46d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_471c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4724: Unknown result type (might be due to invalid IL or missing references)
		//IL_476b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4773: Unknown result type (might be due to invalid IL or missing references)
		//IL_47ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_47c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4809: Unknown result type (might be due to invalid IL or missing references)
		//IL_4811: Unknown result type (might be due to invalid IL or missing references)
		//IL_4858: Unknown result type (might be due to invalid IL or missing references)
		//IL_4860: Unknown result type (might be due to invalid IL or missing references)
		//IL_48a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_48af: Unknown result type (might be due to invalid IL or missing references)
		//IL_48f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_48fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4945: Unknown result type (might be due to invalid IL or missing references)
		//IL_494d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4994: Unknown result type (might be due to invalid IL or missing references)
		//IL_499c: Unknown result type (might be due to invalid IL or missing references)
		//IL_49e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_49eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c63: Unknown result type (might be due to invalid IL or missing references)
		//IL_4caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d50: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ed3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f71: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_500f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5017: Unknown result type (might be due to invalid IL or missing references)
		//IL_505e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5066: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_50b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_50fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5104: Unknown result type (might be due to invalid IL or missing references)
		//IL_514b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5153: Unknown result type (might be due to invalid IL or missing references)
		//IL_519a: Unknown result type (might be due to invalid IL or missing references)
		//IL_51a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_51e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_51f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5238: Unknown result type (might be due to invalid IL or missing references)
		//IL_5240: Unknown result type (might be due to invalid IL or missing references)
		//IL_5287: Unknown result type (might be due to invalid IL or missing references)
		//IL_528f: Unknown result type (might be due to invalid IL or missing references)
		//IL_52d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_52de: Unknown result type (might be due to invalid IL or missing references)
		//IL_5325: Unknown result type (might be due to invalid IL or missing references)
		//IL_532d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5374: Unknown result type (might be due to invalid IL or missing references)
		//IL_537c: Unknown result type (might be due to invalid IL or missing references)
		//IL_53c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_53cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5412: Unknown result type (might be due to invalid IL or missing references)
		//IL_541a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5461: Unknown result type (might be due to invalid IL or missing references)
		//IL_5469: Unknown result type (might be due to invalid IL or missing references)
		//IL_54b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_54b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_54ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_5507: Unknown result type (might be due to invalid IL or missing references)
		//IL_554e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5556: Unknown result type (might be due to invalid IL or missing references)
		//IL_559d: Unknown result type (might be due to invalid IL or missing references)
		//IL_55a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_55ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_563b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5643: Unknown result type (might be due to invalid IL or missing references)
		//IL_568a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5692: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_56e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5728: Unknown result type (might be due to invalid IL or missing references)
		//IL_5730: Unknown result type (might be due to invalid IL or missing references)
		//IL_5777: Unknown result type (might be due to invalid IL or missing references)
		//IL_577f: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_5815: Unknown result type (might be due to invalid IL or missing references)
		//IL_581d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5864: Unknown result type (might be due to invalid IL or missing references)
		//IL_586c: Unknown result type (might be due to invalid IL or missing references)
		//IL_58b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_58bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5902: Unknown result type (might be due to invalid IL or missing references)
		//IL_590a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5951: Unknown result type (might be due to invalid IL or missing references)
		//IL_5959: Unknown result type (might be due to invalid IL or missing references)
		//IL_59a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_59a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_59ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_59f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_5adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_5df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_5edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_601b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6023: Unknown result type (might be due to invalid IL or missing references)
		//IL_606a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6072: Unknown result type (might be due to invalid IL or missing references)
		//IL_60b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_60c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6108: Unknown result type (might be due to invalid IL or missing references)
		//IL_6110: Unknown result type (might be due to invalid IL or missing references)
		//IL_6157: Unknown result type (might be due to invalid IL or missing references)
		//IL_615f: Unknown result type (might be due to invalid IL or missing references)
		//IL_61a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_61ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_61f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_61fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6244: Unknown result type (might be due to invalid IL or missing references)
		//IL_624c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6293: Unknown result type (might be due to invalid IL or missing references)
		//IL_629b: Unknown result type (might be due to invalid IL or missing references)
		//IL_62e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_6331: Unknown result type (might be due to invalid IL or missing references)
		//IL_6339: Unknown result type (might be due to invalid IL or missing references)
		//IL_6380: Unknown result type (might be due to invalid IL or missing references)
		//IL_6388: Unknown result type (might be due to invalid IL or missing references)
		//IL_63cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_63d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_641e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6426: Unknown result type (might be due to invalid IL or missing references)
		//IL_646d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6475: Unknown result type (might be due to invalid IL or missing references)
		//IL_64bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_650b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6513: Unknown result type (might be due to invalid IL or missing references)
		//IL_655a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6562: Unknown result type (might be due to invalid IL or missing references)
		//IL_65a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_65b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_65f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6600: Unknown result type (might be due to invalid IL or missing references)
		//IL_6647: Unknown result type (might be due to invalid IL or missing references)
		//IL_664f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6696: Unknown result type (might be due to invalid IL or missing references)
		//IL_669e: Unknown result type (might be due to invalid IL or missing references)
		//IL_66e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_66ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_6734: Unknown result type (might be due to invalid IL or missing references)
		//IL_673c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6783: Unknown result type (might be due to invalid IL or missing references)
		//IL_678b: Unknown result type (might be due to invalid IL or missing references)
		//IL_67d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_67da: Unknown result type (might be due to invalid IL or missing references)
		//IL_6821: Unknown result type (might be due to invalid IL or missing references)
		//IL_6829: Unknown result type (might be due to invalid IL or missing references)
		//IL_6870: Unknown result type (might be due to invalid IL or missing references)
		//IL_6878: Unknown result type (might be due to invalid IL or missing references)
		//IL_68bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_68c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_690e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6916: Unknown result type (might be due to invalid IL or missing references)
		//IL_695d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6965: Unknown result type (might be due to invalid IL or missing references)
		//IL_69ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_69b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_69fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_6aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_6daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_6db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_6eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_6efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_703f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7047: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> obj = new HashSet<string>((IEqualityComparer<string>)(object)StringComparer.OrdinalIgnoreCase);
		obj.Add("AnchorMacro");
		obj.Add("AutoCrystal");
		ExactMatchGenericFlags = obj;
	}
}
