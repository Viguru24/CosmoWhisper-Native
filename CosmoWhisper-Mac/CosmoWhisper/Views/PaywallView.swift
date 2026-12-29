import SwiftUI
import AppKit

struct PaywallView: View {
    @EnvironmentObject private var store: StoreManager
    var screenshotDemoMode: Bool = false

    var body: some View {
        VStack(alignment: .leading, spacing: 20) {
            Text("CosmoWhisper Premium")
                .font(.system(size: 32, weight: .bold))
            Text("No account needed. Premium is an auto-renewing monthly subscription through your Apple ID, unlocking AI cleanup and premium features. Local dictation stays free.")
                .foregroundColor(.secondary)

            if store.isPremium {
                Label("Premium is active on this Mac.", systemImage: "checkmark.seal.fill")
                    .foregroundColor(.green)
                    .font(.headline)
            } else {
                Button {
                    Task { await store.purchase() }
                } label: {
                    Text(store.product.map { "Subscribe — \($0.displayPrice)/month" } ?? (screenshotDemoMode ? "Subscribe — $4.99/month" : "Subscribe"))
                        .fontWeight(.bold)
                        .frame(maxWidth: 360)
                        .padding(.vertical, 12)
                }
                .buttonStyle(.borderedProminent)
                .disabled(store.isLoading)
            }

            HStack(spacing: 16) {
                Button("Restore Purchases") { Task { await store.restore() } }
                    .disabled(store.isLoading)
                Button("Manage Subscription") {
                    if let url = URL(string: "https://apps.apple.com/account/subscriptions") {
                        NSWorkspace.shared.open(url)
                    }
                }
            }

            if store.isLoading { ProgressView() }
            if let error = store.errorMessage {
                Text(error).foregroundColor(.red).font(.caption)
            }

            Text("Payment is charged to your Apple ID. The subscription renews automatically unless cancelled at least 24 hours before the end of the current period. Manage or cancel anytime in your Apple ID subscription settings.")
                .font(.caption)
                .foregroundColor(.secondary)

            HStack(spacing: 16) {
                Link("Privacy Policy", destination: URL(string: "https://cosmowhisper.com/privacy-mac")!)
                Link("Support", destination: URL(string: "https://cosmowhisper.com/support")!)
                Link("Apple Standard EULA", destination: URL(string: "https://www.apple.com/legal/internet-services/itunes/dev/stdeula/")!)
            }
            .font(.caption)
            Spacer()
        }
        .padding(32)
        .task {
            if !screenshotDemoMode {
                await store.load()
            }
        }
    }
}
