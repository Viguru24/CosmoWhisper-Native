import SwiftUI

struct LibraryView: View {
    var body: some View {
        VStack(alignment: .leading, spacing: 20) {
            Text("Library").font(.system(size: 32, weight: .bold))
            Text("Commands, vocabulary and history live inside the app — use Spells, Vocabulary and Overview in the sidebar. No account or web sign-in is needed.")
                .foregroundColor(.secondary)
            Spacer()
        }
        .padding(32)
    }
}
