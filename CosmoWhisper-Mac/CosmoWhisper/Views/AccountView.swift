import SwiftUI
import AppKit

struct AccountView: View {
    @EnvironmentObject private var store: StoreManager

    var body: some View {
        VStack(alignment: .leading, spacing: 20) {
            Text("Subscription")
                .font(.system(size: 32, weight: .bold))
            Text("CosmoWhisper needs no account and no sign-in. Premium is tied to your Apple ID subscription.")
                .foregroundColor(.secondary)

            Label(store.isPremium ? "Premium active" : "Free plan",
                  systemImage: store.isPremium ? "checkmark.seal.fill" : "person.crop.circle")
                .font(.headline)
                .foregroundColor(store.isPremium ? .green : .primary)

            HStack(spacing: 16) {
                Button("Restore Purchases") { Task { await store.restore() } }
                Button("Manage Subscription") {
                    if let url = URL(string: "https://apps.apple.com/account/subscriptions") {
                        NSWorkspace.shared.open(url)
                    }
                }
            }
            Spacer()
        }
        .padding(32)
        .task { await store.refreshEntitlements() }
    }
}
