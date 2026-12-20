global using System.Buffers;
global using System.Collections.Concurrent;
global using System.Diagnostics.CodeAnalysis;
global using System.Security.Cryptography;
global using System.IO.Compression;
global using System.Reflection;
global using System.Text;
global using System.Text.Json;
global using System.Text.Json.Nodes;
global using System.Text.Json.Serialization;
global using System.Text.RegularExpressions;
global using Godot;
global using Markwardt.GodotServices;
global using Markwardt.LiveAi;
global using Microsoft.Extensions.DependencyInjection;

#if DEBUG
global using Chickensoft.GoDotTest;
global using LightMock;
global using LightMock.Generator;
global using LightMoq;
global using Markwardt.LiveAi.Testing;
global using Shouldly;
#endif
