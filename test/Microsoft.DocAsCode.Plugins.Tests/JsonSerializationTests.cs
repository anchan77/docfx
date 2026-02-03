// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.Plugins.Tests
{
    using System.Collections.Generic;
    using System.Linq;

    using Newtonsoft.Json;
    using Xunit;

    using Microsoft.DocAsCode.Plugins;

    public class JsonSerializationTests
    {
        [Fact]
        public void ManifestItemCollectionRoundtripShouldSucceed()
        {
            var collection = new ManifestItemCollection
            {
                new ManifestItem
                {
                    DocumentType = "Conceptual",
                    SourceRelativePath = "a/b/c.md",
                    IsIncremental = true,
                    Version = "1.0"
                },
                new ManifestItem
                {
                    DocumentType = "ManagedReference",
                    SourceRelativePath = "api/index.yml",
                    IsIncremental = false,
                    Version = "2.0"
                }
            };

            var json = JsonConvert.SerializeObject(collection, Formatting.Indented);
            var deserialized = JsonConvert.DeserializeObject<ManifestItemCollection>(json);

            Assert.NotNull(deserialized);
            Assert.Equal(2, deserialized.Count);
            Assert.Equal("Conceptual", deserialized[0].DocumentType);
            Assert.Equal("a/b/c.md", deserialized[0].SourceRelativePath);
            Assert.True(deserialized[0].IsIncremental);
            Assert.Equal("1.0", deserialized[0].Version);
        }

        [Fact]
        public void ManifestItemCollectionShouldBeSortedOnSerialization()
        {
            var collection = new ManifestItemCollection
            {
                new ManifestItem { SourceRelativePath = "z/file.md" },
                new ManifestItem { SourceRelativePath = "a/file.md" },
                new ManifestItem { SourceRelativePath = "m/file.md" }
            };

            var json = JsonConvert.SerializeObject(collection);
            var deserialized = JsonConvert.DeserializeObject<ManifestItemCollection>(json);

            Assert.Equal("a/file.md", deserialized[0].SourceRelativePath);
            Assert.Equal("m/file.md", deserialized[1].SourceRelativePath);
            Assert.Equal("z/file.md", deserialized[2].SourceRelativePath);
        }

        [Fact]
        public void ManifestItemWithExtensionDataShouldRoundtrip()
        {
            var item = new ManifestItem
            {
                DocumentType = "Conceptual",
                SourceRelativePath = "test.md",
                Metadata = new Dictionary<string, object>
                {
                    ["custom_key"] = "custom_value",
                    ["another_key"] = 42L
                }
            };

            var json = JsonConvert.SerializeObject(item);
            var deserialized = JsonConvert.DeserializeObject<ManifestItem>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("Conceptual", deserialized.DocumentType);
            Assert.Equal("test.md", deserialized.SourceRelativePath);
            Assert.NotNull(deserialized.Metadata);
            Assert.Equal("custom_value", deserialized.Metadata["custom_key"]);
        }

        [Fact]
        public void OutputFileInfoShouldRoundtrip()
        {
            var outputFileInfo = new OutputFileInfo
            {
                RelativePath = "output/file.html",
                LinkToPath = "input/file.md",
                Hash = "abc123",
                Metadata = new Dictionary<string, object>
                {
                    ["extra"] = "data"
                }
            };

            var json = JsonConvert.SerializeObject(outputFileInfo);
            var deserialized = JsonConvert.DeserializeObject<OutputFileInfo>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("output/file.html", deserialized.RelativePath);
            Assert.Equal("input/file.md", deserialized.LinkToPath);
            Assert.Equal("abc123", deserialized.Hash);
            Assert.NotNull(deserialized.Metadata);
            Assert.Equal("data", deserialized.Metadata["extra"]);
        }

        [Fact]
        public void ManifestShouldRoundtrip()
        {
            var manifest = new Manifest
            {
                SourceBasePath = "/src",
                Templates = new List<string> { "template1", "template2" },
                Homepages = new List<HomepageInfo>
                {
                    new HomepageInfo { TocPath = "toc.yml", Homepage = "index.html" }
                },
                Groups = new List<ManifestGroupInfo>
                {
                    new ManifestGroupInfo { Name = "group1", Dest = "dest1" }
                }
            };
            manifest.Files.Add(new ManifestItem
            {
                DocumentType = "Conceptual",
                SourceRelativePath = "doc.md"
            });

            var json = JsonConvert.SerializeObject(manifest, Formatting.Indented);
            var deserialized = JsonConvert.DeserializeObject<Manifest>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("/src", deserialized.SourceBasePath);
            Assert.Equal(2, deserialized.Templates.Count);
            Assert.Equal("template1", deserialized.Templates[0]);
            Assert.Single(deserialized.Homepages);
            Assert.Equal("toc.yml", deserialized.Homepages[0].TocPath);
            Assert.Single(deserialized.Groups);
            Assert.Equal("group1", deserialized.Groups[0].Name);
            Assert.Single(deserialized.Files);
            Assert.Equal("Conceptual", deserialized.Files[0].DocumentType);
        }

        [Fact]
        public void XRefSpecShouldRoundtrip()
        {
            var xrefSpec = new XRefSpec
            {
                Uid = "MyNamespace.MyClass",
                Name = "MyClass",
                Href = "api/myclass.html",
                CommentId = "T:MyNamespace.MyClass"
            };
            xrefSpec["custom"] = "value";

            var json = JsonConvert.SerializeObject(xrefSpec);
            var deserialized = JsonConvert.DeserializeObject<XRefSpec>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("MyNamespace.MyClass", deserialized.Uid);
            Assert.Equal("MyClass", deserialized.Name);
            Assert.Equal("api/myclass.html", deserialized.Href);
            Assert.Equal("T:MyNamespace.MyClass", deserialized.CommentId);
            Assert.Equal("value", deserialized["custom"]);
        }

        [Fact]
        public void FileAndTypeShouldRoundtrip()
        {
            var fileAndType = new FileAndType(
                baseDir: "/base",
                file: "path/to/file.md",
                type: DocumentType.Article,
                sourceDir: "/source",
                destinationDir: "/dest");

            var json = JsonConvert.SerializeObject(fileAndType);
            var deserialized = JsonConvert.DeserializeObject<FileAndType>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("/base", deserialized.BaseDir);
            Assert.Equal("path/to/file.md", deserialized.File);
            Assert.Equal(DocumentType.Article, deserialized.Type);
            Assert.Equal("/source", deserialized.SourceDir);
            Assert.Equal("/dest", deserialized.DestinationDir);
        }

        [Fact]
        public void TreeItemShouldRoundtrip()
        {
            var treeItem = new TreeItem
            {
                Items = new List<TreeItem>
                {
                    new TreeItem
                    {
                        Metadata = new Dictionary<string, object> { ["name"] = "child1" }
                    },
                    new TreeItem
                    {
                        Metadata = new Dictionary<string, object> { ["name"] = "child2" }
                    }
                },
                Metadata = new Dictionary<string, object>
                {
                    ["name"] = "root",
                    ["custom"] = "data"
                }
            };

            var json = JsonConvert.SerializeObject(treeItem, Formatting.Indented);
            var deserialized = JsonConvert.DeserializeObject<TreeItem>(json);

            Assert.NotNull(deserialized);
            Assert.Equal(2, deserialized.Items.Count);
            Assert.Equal("root", deserialized.Metadata["name"]);
            Assert.Equal("data", deserialized.Metadata["custom"]);
            Assert.Equal("child1", deserialized.Items[0].Metadata["name"]);
        }

        [Fact]
        public void UidDefinitionShouldRoundtrip()
        {
            var uidDef = new UidDefinition("MyClass", "file.cs", 10, 5, "path/to/file.cs");

            var json = JsonConvert.SerializeObject(uidDef);
            var deserialized = JsonConvert.DeserializeObject<UidDefinition>(json);

            Assert.NotNull(deserialized);
            Assert.Equal("MyClass", deserialized.Name);
            Assert.Equal("file.cs", deserialized.File);
            Assert.Equal(10, deserialized.Line);
            Assert.Equal(5, deserialized.Column);
            Assert.Equal("path/to/file.cs", deserialized.Path);
        }

        [Fact]
        public void IncrementalInfoShouldSerialize()
        {
            var info = new IncrementalInfo();
            info.ReportStatus(true, IncrementalPhase.Build, "Test details");
            info.ReportProcessorStatus("proc1", false, "Proc1 details");

            var json = JsonConvert.SerializeObject(info, Formatting.Indented);

            Assert.Contains("\"can_incremental\": true", json);
            Assert.Contains("\"details\": \"Test details\"", json);
            Assert.Contains("\"proc1\"", json);
        }

        [Fact]
        public void IncrementalStatusShouldRoundtrip()
        {
            var status = new IncrementalStatus
            {
                CanIncremental = true,
                Details = "Test details",
                IncrementalPhase = IncrementalPhase.Build
            };

            var json = JsonConvert.SerializeObject(status);
            var deserialized = JsonConvert.DeserializeObject<IncrementalStatus>(json);

            Assert.NotNull(deserialized);
            Assert.True(deserialized.CanIncremental);
            Assert.Equal("Test details", deserialized.Details);
            Assert.Equal(IncrementalPhase.Build, deserialized.IncrementalPhase);
        }
    }
}
