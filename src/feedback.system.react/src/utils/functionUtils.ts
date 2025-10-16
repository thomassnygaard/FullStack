export type FeedbackTypeDisplay = {
    key: string,
    text: string,
    color: string
}

export function translateType(category: string): FeedbackTypeDisplay {
    switch (category) {
        case "General":
            return {key: 'General', text: 'Generelle tilbakemeldinger', color: 'secondary.dark'}
        case "Functionality":
            return {key: 'Functionality', text: 'Ønsket funksjonaliteter', color: 'tertiary.light'}
        case "Issue":
            return {key: 'Issue', text: 'Feilsituasjoner', color: '#c68979'}
        default:
            return {key: '', text: '', color: ''}
    }
}