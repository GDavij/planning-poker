import 'package:flutter/material.dart';
import 'package:flutter_dotenv/flutter_dotenv.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mobile/forms/edit-story-modal-form.dart';

void main() {
  setUpAll(() {
    dotenv.testLoad(
      fileInput: 'API_BASE_URL=http://localhost:5000\nENVIRONMENT=test',
    );
  });

  group('EditStoryModal', () {
    testWidgets('renders Create Story mode and validates empty name', (
      tester,
    ) async {
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: EditStoryModal(onSave: (_) {}),
          ),
        ),
      );

      expect(find.text('Create Story'), findsOneWidget);
      expect(find.text('Save'), findsOneWidget);
      expect(find.text('Cancel'), findsOneWidget);

      await tester.tap(find.text('Save'));
      await tester.pump();

      expect(find.text('Name of Story is required'), findsOneWidget);
    });

    testWidgets('renders Edit Story mode with prefilled values', (
      tester,
    ) async {
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: EditStoryModal(
              story: const {
                'storyId': 1,
                'name': 'Sprint Planning',
                'storyNumber': 'PP-101',
                'matchId': 5,
              },
              onSave: (_) {},
            ),
          ),
        ),
      );

      expect(find.text('Edit Story'), findsOneWidget);
      expect(find.text('Sprint Planning'), findsOneWidget);
      expect(find.text('PP-101'), findsOneWidget);
    });
  });
}
