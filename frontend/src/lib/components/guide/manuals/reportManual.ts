import type { GuideItem } from '../types';

export const reportManual: GuideItem[] = [
	{
		label: '1',
		title: 'Introduktion',
		content:
			'Välkommen till rapportsidan. Här får du en översikt över den tid du har registrerat på olika uppgifter och kan skapa rapporter i CSV-format baserat på dessa. Du navigerar i denna manual genom att klicka på pilknapparna eller på navigeringsprickarna längst ned.'
	},
	{
		label: '2',
		title: 'Navigera',
		content:
			'I denna tabell visas de uppgifter du är medlem i som rader. Du kan filtrera mellan uppgifter du inte har registrerat någon tid på och de du har registrerat tid på.',
		src: '/manual/report/report_exclude_empty.gif',
		alt: 'bild1'
	},
	{
		label: '3',
		title: 'Navigera',
		content:
			"Du kan navigera mellan olika år med hjälp av pilknapparna uppe till höger. Om du inte befinner dig i det aktuella året visas en blå 'I år'-knapp som låter dig snabbt återgå till nuvarande år.",
		src: '/manual/report/report_navigate.gif',
		alt: 'bild2'
	},
	{
		label: '4',
		title: 'Exportera rapport',
		content:
			"Du kan exportera en rapport av registrerade tider genom att klicka på den gröna 'Ladda ned'-knappen.",
		src: '/manual/report/report_export.gif',
		alt: 'bild3'
	},
	{
		label: '5',
		title: 'Sammanfattning',
		content:
			'Du har nu gått igenom manualen för rapportsidan. Du kan gärna gå igenom den igen eller stänga den genom att klicka på krysset uppe i högra hörnet.'
	}
];
