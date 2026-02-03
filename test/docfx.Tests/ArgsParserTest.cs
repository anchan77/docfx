// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Microsoft.DocAsCode.Tests
{
    using System;

    using Microsoft.DocAsCode.Plugins;
    using Microsoft.DocAsCode.SubCommands;

    using Xunit;

    [Collection("docfx STA")]
    public class ArgsParserTest
    {
        [Fact]
        [Trait("Related", "docfx")]
        public void TestHelpCommandParser()
        {
            var args = new string[] { "help" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestHelpFlag()
        {
            var args = new string[] { "-h" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestVersionFlag()
        {
            var args = new string[] { "-v" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestCommandCreatorsExist()
        {
            var args = new string[0];
            var controller = ArgsParser.Instance.Parse(args);

            // Verify all expected command creators are available
            Assert.True(controller.TryGetCommandCreator("metadata", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("build", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("serve", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("init", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("help", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("pdf", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("merge", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("template", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("dependency", out ISubCommandCreator _));
            Assert.True(controller.TryGetCommandCreator("download", out ISubCommandCreator _));
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestServeCommandParserWithHelp()
        {
            var args = new string[] { "serve", "-h" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestServeCommandParser()
        {
            var args = new string[] { "serve" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(ServeCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestInitCommandParserWithHelp()
        {
            var args = new string[] { "init", "--help" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestInitCommandParser()
        {
            var args = new string[] { "init" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(InitCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestBuildCommandParserWithHelp()
        {
            var args = new string[] { "build", "--help" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestMetadataCommandParserWithHelp()
        {
            var args = new string[] { "metadata", "--help" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }

        [Fact]
        [Trait("Related", "docfx")]
        public void TestPdfCommandParserWithHelp()
        {
            var args = new string[] { "pdf", "--help" };
            var controller = ArgsParser.Instance.Parse(args);
            var command = controller.Create();
            Assert.Equal(typeof(HelpCommand), command.GetType());
        }
    }
}
