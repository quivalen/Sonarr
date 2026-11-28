using System.Collections.Generic;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using NzbDrone.Core.RootFolders;
using NzbDrone.Core.Tags;
using NzbDrone.Core.Test.Framework;
using NzbDrone.Test.Common;

namespace NzbDrone.Core.Test.RootFolderTests
{
    [TestFixture]
    public class TagRootFolderValidatorFixture : CoreTest<TagRootFolderValidator>
    {
        [SetUp]
        public void SetUp()
        {
            Mocker.GetMock<ITagRepository>()
                .Setup(repository => repository.GetTags(It.IsAny<HashSet<int>>()))
                .Returns(new List<Tag> { new Tag { Id = 1, Label = "virtual", RequiredRootFolderId = 2 } });

            Mocker.GetMock<IRootFolderRepository>()
                .Setup(repository => repository.All())
                .Returns(new[] { new RootFolder { Id = 2, Path = @"C:\media\virtual".AsOsAgnostic() } });
        }

        [Test]
        public void should_leave_untagged_titles_unrestricted()
        {
            Subject.FindFailure(new HashSet<int>(), @"C:\media\local\Title".AsOsAgnostic()).Should().BeNull();
        }

        [TestCase(@"C:\media\virtual", true, true)]
        [TestCase(@"C:\media\virtual\Title", true, false)]
        [TestCase(@"C:\media\virtual\Title", false, true)]
        [TestCase(@"C:\media\virtual\Group\Title", false, true)]
        [TestCase(@"C:\media\virtual", false, false)]
        [TestCase(@"C:\media\virtual-other\Title", false, false)]
        [TestCase(@"C:\media\virtual\..\local\Title", false, false)]
        [TestCase("C:\\media\\virtual\u200b\\Title", false, false)]
        public void should_check_the_selected_root_or_title_location(string path, bool isRootFolder, bool allowed)
        {
            var failure = Subject.FindFailure(new HashSet<int> { 1 }, path.AsOsAgnostic(), isRootFolder);

            (failure == null).Should().Be(allowed);
        }

        [Test]
        public void should_reject_a_rule_with_a_missing_root_folder()
        {
            Mocker.GetMock<IRootFolderRepository>()
                .Setup(repository => repository.All())
                .Returns(new RootFolder[0]);

            Subject.FindFailure(new HashSet<int> { 1 }, @"C:\media\virtual\Title".AsOsAgnostic()).Should().NotBeNull();
        }
    }
}
