import SwiftUI

struct IntelligenceView: View {
    @AppStorage("aiPersonality") private var aiPersonality = "balanced"

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text("The Big Brain")
                .font(.system(size: 32, weight: .bold))
            Text("Customize the voice inside your machine.")
                .foregroundColor(.secondary)
                .padding(.bottom, 24)
            
            VStack(alignment: .leading, spacing: 24) {
                dictationEngineSection
                aiPersonalitySection
            }
            .padding(24)
            .background(Color(red: 10/255, green: 15/255, blue: 30/255))
            .cornerRadius(16)
            .overlay(RoundedRectangle(cornerRadius: 16).stroke(Color.blue.opacity(0.1), lineWidth: 1))
            
            Spacer()
        }
    }
    
    private var dictationEngineSection: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text("Dictation & AI Engine")
                .font(.headline)
            
            HStack(spacing: 10) {
                Image(systemName: "lock.shield.fill")
                    .foregroundColor(.green)
                Text("CosmoWhisper Private macOS Engine")
                    .font(.system(size: 14, weight: .semibold))
            }
            .padding(.horizontal, 12)
            .padding(.vertical, 8)
            .background(Color.white.opacity(0.05))
            .cornerRadius(8)
            
            Text("No account, no external API keys, and no third-party sign-in required. Choose how CosmoWhisper polishes your dictated text below.")
                .font(.subheadline)
                .foregroundColor(.secondary)
        }
    }
    
    private var aiPersonalitySection: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack {
                Image(systemName: "message.fill")
                    .font(.caption)
                Text("Writing Style (Vibe Check)")
                    .font(.headline)
            }
            
            HStack(spacing: 8) {
                personalityButton(title: "All Raw", subtitle: "Literal. No fixes.", type: "literal")
                personalityButton(title: "Straight Talk", subtitle: "No fluff, concise", type: "concise")
                personalityButton(title: "The Sweet Spot", subtitle: "Verbatim with fixes", type: "balanced")
                personalityButton(title: "Storyteller", subtitle: "Professional polish", type: "detailed")
            }
        }
        .padding(16)
        .background(Color.white.opacity(0.03))
        .cornerRadius(12)
    }
    
    private func personalityButton(title: String, subtitle: String, type: String) -> some View {
        let isSelected = aiPersonality == type
        let color: Color = (type == "balanced") ? .purple : .blue
        
        return Button(action: { aiPersonality = type }) {
            VStack(spacing: 4) {
                Text(title)
                    .fontWeight(.bold)
                    .foregroundColor(isSelected ? .white : .gray)
                Text(subtitle)
                    .font(.caption)
                    .foregroundColor(isSelected ? .white.opacity(0.7) : .gray)
            }
            .frame(maxWidth: .infinity)
            .padding(.vertical, 12)
            .background(isSelected ? color.opacity(0.3) : Color.white.opacity(0.05))
            .cornerRadius(8)
            .overlay(RoundedRectangle(cornerRadius: 8).stroke(isSelected ? color : Color.clear, lineWidth: 1))
        }
        .buttonStyle(.plain)
    }
    

}
