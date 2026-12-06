import 'package:flutter_test/flutter_test.dart';
import 'package:mobile/models/auth-models.dart';
import 'package:mobile/models/matches-models.dart';

void main() {
  group('Auth models', () {
    test('Me serializes and deserializes accountId', () {
      final json = {'accountId': 42};
      final me = Me.fromJson(json);

      expect(me.accountId, 42);
      expect(me.toJson(), json);
    });
  });

  group('Match models', () {
    test('ListMatchesQueryResponse roundtrips through JSON', () {
      final json = {
        'matchId': 10,
        'description': 'Sprint 14 Estimation',
        'hasStarted': true,
        'hasClosed': false,
      };
      final model = ListMatchesQueryResponse.fromJson(json);

      expect(model.matchId, 10);
      expect(model.description, 'Sprint 14 Estimation');
      expect(model.hasStarted, isTrue);
      expect(model.hasClosed, isFalse);
      expect(model.toJson(), json);
    });

    test('ListRolesQueryResponse roundtrips through JSON', () {
      final json = {
        'roleId': 2,
        'name': 'Backend Engineer',
        'abbreviation': 'BE',
      };
      final model = ListRolesQueryResponse.fromJson(json);

      expect(model.roleId, 2);
      expect(model.name, 'Backend Engineer');
      expect(model.abbreviation, 'BE');
      expect(model.toJson(), json);
    });

    test('StartMatchCommandResponse and StoryPointResponse roundtrip', () {
      final start = StartMatchCommandResponse.fromJson({'matchId': 7});
      expect(start.matchId, 7);
      expect(start.toJson(), {'matchId': 7});

      final pointJson = {'points': 5, 'participantName': 'Alice'};
      final point = StoryPointResponse.fromJson(pointJson);
      expect(point.points, 5);
      expect(point.participantName, 'Alice');
      expect(point.toJson(), pointJson);
    });

    test('Story, Vote, and Participant roundtrip through JSON', () {
      final storyJson = {'storyId': 3, 'name': 'Add lockfile', 'matchId': 10};
      final story = Story.fromJson(storyJson);
      expect(story.toJson(), storyJson);

      final voteJson = {'storyId': 3, 'hasVotedAlready': true, 'points': 8};
      final vote = Vote.fromJson(voteJson);
      expect(vote.toJson(), voteJson);

      final participantJson = {
        'accountId': 9,
        'roleName': 'QA',
        'isSpectating': false,
        'participantName': 'Bob',
        'votes': [voteJson],
      };
      final participant = Participant.fromJson(participantJson);
      expect(participant.votes, hasLength(1));
      expect(participant.votes.first.points, 8);
      expect(participant.toJson(), participantJson);
    });
  });
}
